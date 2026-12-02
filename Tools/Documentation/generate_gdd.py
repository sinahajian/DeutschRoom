"""Build the trilingual GDD and self-contained, A4 presentation documents."""
from pathlib import Path
import argparse,base64,collections,hashlib,html,json,os,re,shutil,subprocess,tempfile
from concurrent.futures import ThreadPoolExecutor
R=Path(__file__).resolve().parents[2]
D=R/'Documentation'; OUT=D/'Presentation'
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--check',action='store_true',help='Check that Markdown, HTML and PDF match their current source files.')
args=parser.parse_args()
manifest_path=OUT/'build-manifest.json'
def digest(path): return hashlib.sha256(path.read_bytes()).hexdigest()
if args.check:
 if not manifest_path.exists(): raise SystemExit('GDD outputs have no build manifest; regenerate them.')
 manifest=json.loads(manifest_path.read_text())
 stale=[name for group in ('inputs','outputs') for name,expected in manifest[group].items()
        if not (R/name).is_file() or digest(R/name)!=expected]
 if stale: raise SystemExit('GDD outputs require regeneration: '+', '.join(stale))
 print('PASS: GDD.md and all three HTML/PDF editions match their current sources.')
 raise SystemExit(0)

data=json.loads((OUT/'content.json').read_text())
lessons=json.loads((R/'Assets/Resources/Lessons/IntroA11.json').read_text())['tasks']
assert len(lessons)==428
assert lessons[0]['targetName']=='Loeffel_Spoon' and lessons[-1]['id']=='CUR-430'
assert collections.Counter(t['kind'] for t in lessons)=={'P':106,'I':92,'G':90,'C':140}
levels=[]
for level in dict.fromkeys(t['level'] for t in lessons):
 indices=[i+1 for i,t in enumerate(lessons) if t['level']==level]
 levels.append([level,f'{min(indices)}–{max(indices)}',str(len(indices))])
assets=OUT/'assets';assets.mkdir(exist_ok=True)
def uri(path,mime):return f'data:{mime};base64,'+base64.b64encode(path.read_bytes()).decode()
fontfa=uri(R/'Tools/Localization/Fonts/NotoNaskhArabic-Regular.ttf','font/ttf')
fonten=uri(R/'Tools/Localization/Fonts/NotoSans-Regular.ttf','font/ttf')
brand_path=R/'Assets/Art/Branding/DeutschRoom-icon.png'
brand=uri(brand_path,'image/png')
for file in {'kitchen-after.png','living-room-after.png','bedroom-1-after.png','bathroom-after.png','kitchen-final-tools-after.png','clarity-Loeffel_Spoon-after.png'}:
 target=assets/(Path(file).stem+'.jpg')
 if not target.exists() or (D/'VisualReview'/file).stat().st_mtime > target.stat().st_mtime:
  subprocess.run(['sips','-s','format','jpeg','-s','formatOptions','82','-Z','1400',str(D/'VisualReview'/file),'--out',str(target)],check=True,stdout=subprocess.DEVNULL)
def img(file):return uri(assets/(Path(file).stem+'.jpg'),'image/jpeg')
def esc(s):return html.escape(s)
def txt(v,l):return v[l] if isinstance(v,dict) else v
def dig(s,l):
 s=str(s)
 return s.translate(str.maketrans('0123456789','۰۱۲۳۴۵۶۷۸۹')) if l=='fa' else s
LABELS={
 'fa':dict(name='فارسی',title='سند طراحی بازی',tag='یادگیری آلمانی با زندگی در یک خانهٔ سه‌بعدی',edition='نسخهٔ ارائه',date='۲ دسامبر ۲۰۲۶',contents='راهنمای سند',overview='از ایدهٔ بازی تا تجربهٔ بازیکن',tasks='وظیفهٔ آموزشی',targets='هدف در محیط',support='زبان راهنما',page='صفحه',level=['بخش محتوا','شمارهٔ وظایف','تعداد'],read='دیدن · شنیدن · انجام‌دادن',toc='فهرست',screen='طرح شماتیک رابط؛ برای توضیح جای عناصر',word='قاشق',repeat='تکرار دستور',map='نقشه',task='وظیفه',notice='دستور آلمانی + ترجمه',move='حرکت',actions='تعامل با شیء'),
 'en':dict(name='English',title='Game Design Document',tag='Learning German through everyday life in a 3D home',edition='Presentation edition',date='2 December 2026',contents='Document guide',overview='From the game concept to the player experience',tasks='Learning tasks',targets='World targets',support='Support languages',page='Page',level=['Content band','Task numbers','Count'],read='Observe · Listen · Act',toc='Contents',screen='Interface schematic showing the role and position of elements',word='Spoon',repeat='Replay instruction',map='Map',task='Task',notice='German instruction + translation',move='Move',actions='Object interaction'),
 'de':dict(name='Deutsch',title='Game Design Document',tag='Deutsch lernen durch Alltagshandlungen in einer 3D-Wohnung',edition='Präsentationsausgabe',date='2. Dezember 2026',contents='Wegweiser',overview='Von der Spielidee zum Spielerlebnis',tasks='Lernaufgaben',targets='Ziele in der Welt',support='Hilfssprachen',page='Seite',level=['Inhaltsbereich','Aufgabennummern','Anzahl'],read='Sehen · Hören · Handeln',toc='Inhalt',screen='Schematische Oberfläche mit Funktion und Position der Elemente',word='Löffel',repeat='Anweisung wiederholen',map='Karte',task='Aufgabe',notice='Deutsche Anweisung + Übersetzung',move='Bewegen',actions='Objektinteraktion')}
css='''
@font-face{font-family:DocArabic;src:url(FONTFA)}
@font-face{font-family:DocSans;src:url(FONTEN)}
:root{--ink:#172e3b;--navy:#143443;--teal:#126e70;--mint:#9ae2ca;--muted:#607681;--line:#dce7e7;--paper:#f4f8f7;--gold:#c29445}
*{box-sizing:border-box}html{background:#dce5e6}body{margin:0;color:var(--ink);font-family:DocSans,Arial,sans-serif;font-size:10.4pt;line-height:1.65}body.fa{font-family:DocArabic,serif;font-size:12.3pt;line-height:1.9}strong{font-weight:700}bdi,.latin{font-family:DocSans,Arial,sans-serif;direction:ltr;unicode-bidi:isolate}.sheet{width:210mm;height:297mm;margin:9mm auto;background:white;position:relative;padding:17mm 17mm 20mm;overflow:hidden;break-after:page;box-shadow:0 6px 30px #17313e20}.sheet:last-child{break-after:auto}.sheet:before{content:'';position:absolute;inset-block-start:0;inset-inline-start:0;width:100%;height:2mm;background:linear-gradient(90deg,var(--navy) 0%,var(--teal) 68%,var(--mint) 68%)}
.page-head{display:flex;justify-content:space-between;align-items:center;color:var(--muted);font-family:DocSans,Arial;font-size:8pt;letter-spacing:.04em;border-bottom:1px solid var(--line);padding-bottom:4mm;margin-bottom:8mm;direction:ltr}.section-no{display:inline-flex;align-items:center;justify-content:center;min-width:12mm;height:9mm;border-radius:3mm;background:var(--navy);color:var(--mint);font-size:11pt;font-family:DocSans}.title-row{display:flex;gap:4mm;align-items:center;margin-bottom:2mm}.kicker{color:var(--teal);font-size:9pt;margin-bottom:2mm;font-weight:700}.fa .kicker{font-size:11pt}.title-row h1{font-size:25pt;line-height:1.3;margin:0;font-weight:700;letter-spacing:-.7px}.fa .title-row h1{font-size:28pt;letter-spacing:0;line-height:1.6}.body{padding-top:2mm}p{margin:0 0 4mm}h2{font-size:13pt;line-height:1.4;margin:5mm 0 2mm;color:var(--teal)}.fa h2{font-size:17pt}.lead{font-size:11.2pt;line-height:1.75;color:#385460;margin-bottom:6mm}.fa .lead{font-size:13.6pt;line-height:1.9}.callout{border-inline-start:1.1mm solid var(--teal);padding:3mm 4mm;background:#eef7f4;color:#204e51;border-radius:2mm; margin:4mm 0;font-size:10pt}.fa .callout{font-size:12pt}.cards{display:grid;grid-template-columns:1fr 1fr;gap:4mm;margin:5mm 0}.card{border:1px solid var(--line);border-radius:3mm;padding:4mm;background:linear-gradient(135deg,#fff,#f6faf8);break-inside:avoid}.card-no{font-family:DocSans;font-size:15pt;line-height:1.2;color:var(--teal);margin-bottom:2mm}.card h2{font-size:12pt;margin:0 0 2mm}.fa .card h2{font-size:16pt}.card p{font-size:9.4pt;line-height:1.65;margin:0}.fa .card p{font-size:11.5pt;line-height:1.9}table{width:100%;border-collapse:collapse;font-size:9.5pt;margin:4mm 0 5mm;table-layout:fixed}th{background:var(--navy);color:white;text-align:start;padding:2.5mm 3mm;font-weight:400}td{padding:2.4mm 3mm;vertical-align:top;border-bottom:1px solid var(--line);overflow-wrap:break-word}tr:nth-child(even) td{background:#f3f8f6}.fa table{font-size:11.5pt;line-height:1.65}.layout-controls table{font-size:9pt}.fa .layout-controls table{font-size:10.6pt}.layout-controls td{padding:2mm 2.5mm}.layout-curriculum table td,.layout-curriculum table th{text-align:center;padding:2mm}.layout-curriculum table th:nth-child(4),.layout-curriculum table td:nth-child(4){width:43%;text-align:start}.layout-curriculum table th:nth-child(1){width:15%}.layout-curriculum table th:nth-child(2){width:25%}.layout-curriculum table th:nth-child(3){width:17%}.fa .layout-curriculum table{font-size:10.8pt}.flow{margin:5mm 0}.flow-row{display:grid;grid-template-columns:10mm 1fr;gap:4mm;position:relative;padding:0 0 5mm}.flow-no{display:flex;align-items:center;justify-content:center;width:9mm;height:9mm;border-radius:50%;background:#e3f3ec;color:var(--teal);font-size:10pt;font-family:DocSans}.flow-row:not(:last-child):before{content:'';position:absolute;inset-inline-start:4.3mm;top:10mm;bottom:1mm;width:.45mm;background:#cbe1db}.flow-row h2{margin:0 0 1mm;font-size:12pt}.fa .flow-row h2{font-size:16pt}.flow-row p{margin:0;font-size:9.8pt}.fa .flow-row p{font-size:12pt}.gallery{display:grid;grid-template-columns:1fr 1fr;gap:4mm;margin:5mm 0}.gallery figure{margin:0}.gallery img{width:100%;height:48mm;object-fit:cover;border-radius:2.5mm}.gallery figcaption{font-size:8pt;color:var(--muted);padding:1mm 0}.fa .gallery figcaption{font-size:10pt}.wide-image{margin:5mm 0}.wide-image img{width:100%;height:82mm;object-fit:cover;border-radius:3mm}.wide-image figcaption{color:var(--muted);font-size:8pt;padding-top:1mm}.fa .wide-image figcaption{font-size:10pt}.footer{position:absolute;bottom:9mm;left:17mm;right:17mm;display:flex;justify-content:space-between;align-items:center;border-top:1px solid var(--line);padding-top:3mm;font-family:DocSans;font-size:7.3pt;color:var(--muted);direction:ltr}
.cover{padding:0;background:var(--navy);color:white}.cover:before{height:3mm}.cover-top{padding:19mm 17mm 8mm}.cover-tag{display:inline-block;border:1px solid #6d9c9b;border-radius:20mm;padding:1.2mm 4mm;color:var(--mint);font-size:8pt;font-family:DocSans}.brand-icon{position:absolute;top:14mm;inset-inline-end:17mm;width:21mm;height:21mm;border-radius:4mm}.cover h1{font-family:DocSans;font-size:47pt;letter-spacing:-2.7px;line-height:1.2;direction:ltr;margin:7mm 0 3mm;font-weight:700}.cover h2{color:white;font-size:21pt;font-weight:400;margin:0}.fa .cover h2{font-size:27pt}.cover-desc{color:#d0e4e6;max-width:155mm;margin:2mm 0 5mm;font-size:11.2pt}.fa .cover-desc{font-size:14pt}.hero{height:108mm;width:100%;object-fit:cover;display:block}.cover-bottom{padding:7mm 17mm}.cover-rule{height:1mm;background:var(--mint);width:18mm;margin-bottom:4mm}.badge-row{display:flex;gap:3mm;margin-top:3mm}.badge{flex:1;background:#254b59;border:1px solid #426371;border-radius:3mm;padding:3mm;text-align:center}.badge b{display:block;color:var(--mint);font-family:DocSans;font-size:22pt;line-height:1.2}.badge span{font-size:8.5pt;color:#e3efec}.fa .badge span{font-size:11.2pt}.cover-date{margin-top:5mm;color:#b1cccf;font-size:8pt}.fa .cover-date{font-size:11pt}.cover .footer{color:#bed3d9;border-color:#41606a}.toc-intro{font-size:12pt;line-height:1.8;color:var(--muted);margin:7mm 0}.fa .toc-intro{font-size:15pt}.toc-grid{display:grid;grid-template-columns:1fr 1fr;gap:0 7mm;margin-top:6mm}.toc-item{display:flex;align-items:center;gap:3mm;padding:4mm 0;border-bottom:1px solid var(--line);text-decoration:none;color:var(--ink);font-size:10pt;line-height:1.5}.fa .toc-item{font-size:12.2pt}.toc-num{font-family:DocSans;color:var(--teal);font-size:9pt}.toc-page{margin-inline-start:auto;color:var(--muted);font-family:DocSans;font-size:8pt}.vocabulary{display:flex;align-items:center;gap:6mm;background:#f3f8f6;border:1px solid var(--line);border-radius:3mm;overflow:hidden;margin:5mm 0}.vocabulary img{width:65mm;height:46mm;object-fit:cover}.vocabulary .term{font-family:DocSans;font-size:27pt;font-weight:700;direction:ltr}.vocabulary .translation{color:var(--teal);font-size:14pt}.hud{background:var(--navy);border-radius:4mm;height:60mm;position:relative;margin:5mm 0 2mm;color:white;font-size:8pt;font-family:DocSans;direction:ltr}.hud-box{position:absolute;background:#42616c;border:1px solid #77aaa7;border-radius:2mm;padding:2mm 3mm}.hud-map{top:4mm;left:4mm;width:27mm;height:20mm;text-align:center}.hud-task{top:4mm;right:4mm;width:37mm;text-align:center}.hud-notice{top:24mm;left:36mm;right:36mm;text-align:center;background:#21585d}.hud-move{bottom:4mm;left:9mm;border-radius:50%;height:23mm;width:23mm;display:flex;align-items:center;justify-content:center}.hud-action{bottom:5mm;right:5mm}.hud-aim{position:absolute;left:50%;top:48%;color:var(--mint);font-size:20pt}.hud-caption{font-size:8pt;color:var(--muted);margin:0 0 5mm}.fa .hud-caption{font-size:10pt}.fa .hud-box{font-family:DocArabic;font-size:11pt;direction:rtl}
.layout-technical td{padding-top:1.6mm;padding-bottom:1.6mm}@page{size:A4;margin:0}@media print{html,body{background:white}.sheet{margin:0;box-shadow:none}*{-webkit-print-color-adjust:exact;print-color-adjust:exact}a{text-decoration:none;color:inherit}}
'''.replace('FONTFA',fontfa).replace('FONTEN',fonten)
def block_html(b,l):
 k=b['type']
 if k in ['p','lead','h','call']:
  tag='h2' if k=='h' else 'div' if k=='call' else 'p'
  cl=' class="lead"' if k=='lead' else ' class="callout"' if k=='call' else ''
  return f'<{tag}{cl}>{esc(txt(b["text"],l))}</{tag}>'
 if k=='cards':
  return '<div class="cards">'+''.join(f'<div class="card"><div class="card-no">{esc(i["n"])}</div><h2>{esc(txt(i["title"],l))}</h2><p>{esc(txt(i["body"],l))}</p></div>' for i in b['items'])+'</div>'
 if k in ['table','levels']:
  headers=LABELS[l]['level']+[{'fa':'محور تمرین','en':'Practice focus','de':'Übungsschwerpunkt'}[l]] if k=='levels' else txt(b['headers'],l)
  rows=[row+[b['focus'][l][i]] for i,row in enumerate(levels)] if k=='levels' else [txt(row,l) for row in b['rows']]
  return '<table><thead><tr>'+''.join('<th>'+esc(h)+'</th>' for h in headers)+'</tr></thead><tbody>'+''.join('<tr>'+''.join('<td>'+esc(dig(c,l) if k=='levels' and j in [1,2] else c)+'</td>' for j,c in enumerate(row))+'</tr>' for row in rows)+'</tbody></table>'
 if k=='flow':
  return '<div class="flow">'+''.join(f'<div class="flow-row"><span class="flow-no">{esc(txt(row,l)[0])}</span><div><h2>{esc(txt(row,l)[1])}</h2><p>{esc(txt(row,l)[2])}</p></div></div>' for row in b['items'])+'</div>'
 if k=='gallery':
  return '<div class="gallery">'+''.join(f'<figure><img src="{img(f)}" alt="{esc(txt(c,l))}"><figcaption>{esc(txt(c,l))}</figcaption></figure>' for f,c in b['items'])+'</div>'
 if k=='image':return f'<figure class="wide-image"><img src="{img(b["file"])}" alt="{esc(txt(b["caption"],l))}"><figcaption>{esc(txt(b["caption"],l))}</figcaption></figure>'
 if k=='vocabulary':return f'<div class="vocabulary"><img src="{img("clarity-Loeffel_Spoon-after.png")}" alt="der Löffel"><div><div class="term">der Löffel</div><div class="translation">{esc(LABELS[l]["word"])}</div></div></div>'
 if k=='hud':
  z=LABELS[l]
  return f'<div class="hud"><div class="hud-box hud-map">{z["map"]}<br>⌁</div><div class="hud-box hud-task">{z["task"]} {dig(5,l)}<br>{z["repeat"]}</div><div class="hud-box hud-notice">{z["notice"]}</div><span class="hud-aim">+</span><div class="hud-box hud-move">{z["move"]}</div><div class="hud-box hud-action">{z["actions"]}</div></div><p class="hud-caption">{z["screen"]}</p>'
 raise ValueError(k)
def footer(l,n):return f'<footer class="footer"><span>DEUTSCHROOM · GAME DESIGN DOCUMENT</span><span>{LABELS[l]["page"]} {dig(n,l)} / {dig(len(data["pages"])+2,l)}</span></footer>'
files=[]
for l in data['languages']:
 z=LABELS[l];direction='rtl' if l=='fa' else 'ltr'
 cover=f'''<section class="sheet cover" id="cover"><img class="brand-icon" src="{brand}" alt="DeutschRoom"><div class="cover-top"><div class="cover-tag">GAME DESIGN · {z['edition']}</div><h1>DeutschRoom</h1><h2>{z['title']}</h2><p class="cover-desc">{z['tag']}</p></div><img class="hero" src="{img('kitchen-after.png')}" alt="DeutschRoom kitchen"><div class="cover-bottom"><div class="cover-rule"></div><div>{z['read']}</div><div class="badge-row"><div class="badge"><b>428</b><span>{z['tasks']}</span></div><div class="badge"><b>132</b><span>{z['targets']}</span></div><div class="badge"><b>4</b><span>{z['support']}</span></div></div><div class="cover-date">{z['date']} · {z['name']}</div></div>{footer(l,1)}</section>'''
 toc=f'<section class="sheet" id="contents"><div class="page-head"><span>DEUTSCHROOM</span><span>{z["toc"]}</span></div><div class="kicker">GAME DESIGN DOCUMENT</div><div class="title-row"><h1>{z["contents"]}</h1></div><p class="toc-intro">{z["overview"]}</p><div class="toc-grid">'+''.join(f'<a class="toc-item" href="#section-{i}"><span class="toc-num">{i:02}</span><span>{esc(txt(pg["title"],l))}</span><span class="toc-page">{dig(i+2,l)}</span></a>' for i,pg in enumerate(data['pages'],1))+f'</div>{footer(l,2)}</section>'
 sections=''
 for i,pg in enumerate(data['pages'],1):
  sections+=f'<section class="sheet section-{i} layout-{pg.get('layout','default')}" id="section-{i}"><header class="page-head"><span>DEUTSCHROOM</span><span>GAME DESIGN DOCUMENT</span></header><div class="kicker">{esc(txt(pg["kicker"],l))}</div><div class="title-row"><span class="section-no">{i:02}</span><h1>{esc(txt(pg["title"],l))}</h1></div><div class="body">'+''.join(block_html(b,l) for b in pg['blocks'])+f'</div>{footer(l,i+2)}</section>'
 script='''<script>document.fonts.ready.then(()=>{let report=[...document.querySelectorAll('.sheet')].map(e=>{let f=e.querySelector('.footer'),body=e.querySelector('.body'),bottom=body?body.getBoundingClientRect().bottom:e.querySelector('.cover-bottom,.toc-grid').getBoundingClientRect().bottom;return {id:e.id,overflow:e.scrollHeight>e.clientHeight+1,contentBottom:Math.round(bottom-e.getBoundingClientRect().top),footerTop:Math.round(f.getBoundingClientRect().top-e.getBoundingClientRect().top),overlap:bottom>f.getBoundingClientRect().top-10}});document.documentElement.dataset.layout=JSON.stringify(report);});</script>'''
 doc=f'<!doctype html><html lang="{l}" dir="{direction}"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>DeutschRoom — {z["title"]} · {z["name"]}</title><style>{css}</style></head><body class="{l}">{cover}{toc}{sections}{script}</body></html>'
 f=D/f'GDD-{l}.html';f.write_text(doc);files.append(str(f))
# Archive the living requirement registry and implementation history, preserving
# IDs and their original meanings; presentation text contains only game design.
archive=D/'GDD-Technical-2026-11-30.md'
if not archive.exists():archive.write_text((D/'GDD.md').read_text())
def block_md(b,l):
 k=b['type']
 if k in ['p','lead']:return txt(b['text'],l)+'\n'
 if k=='h':return '#### '+txt(b['text'],l)+'\n'
 if k=='call':return '> '+txt(b['text'],l)+'\n'
 if k=='cards':return '\n'.join('#### '+i['n']+' · '+txt(i['title'],l)+'\n\n'+txt(i['body'],l)+'\n' for i in b['items'])
 if k in ['table','levels']:
  headers=LABELS[l]['level']+[{'fa':'محور تمرین','en':'Practice focus','de':'Übungsschwerpunkt'}[l]] if k=='levels' else txt(b['headers'],l)
  rows=[row+[b['focus'][l][i]] for i,row in enumerate(levels)] if k=='levels' else [txt(row,l) for row in b['rows']]
  return '| '+' | '.join(headers)+' |\n| '+' | '.join(['---']*len(headers))+' |\n'+''.join('| '+' | '.join(c.replace('|','/') for c in row)+' |\n' for row in rows)
 if k=='flow':return '\n'.join(f'{i}. **{txt(row,l)[1]}** — {txt(row,l)[2]}' for i,row in enumerate(b['items'],1))+'\n'
 if k=='gallery':return '\n'.join(f'![{txt(c,l)}](VisualReview/{f})\n' for f,c in b['items'])
 if k=='image':return f'![{txt(b["caption"],l)}](VisualReview/{b["file"]})\n'
 if k=='vocabulary':return '**der Löffel — '+LABELS[l]['word']+'**\n'
 if k=='hud':return '*'+LABELS[l]['screen']+'*\n'
 raise ValueError(k)
md='# DeutschRoom — Game Design Document\n\n[فارسی](#فارسی) · [English](#english) · [Deutsch](#deutsch)\n\n'
md+='<img src="../Assets/Art/Branding/DeutschRoom-icon.png" width="112" alt="DeutschRoom">\n\n'
md+='| Format / قالب | فارسی | English | Deutsch |\n| --- | --- | --- | --- |\n'
md+='| PDF · ارائه / Share | [GDD-fa.pdf](GDD-fa.pdf) | [GDD-en.pdf](GDD-en.pdf) | [GDD-de.pdf](GDD-de.pdf) |\n'
md+='| HTML · نمایش رنگی / Read | [GDD-fa.html](GDD-fa.html) | [GDD-en.html](GDD-en.html) | [GDD-de.html](GDD-de.html) |\n'
md+='| Markdown · Git | [فارسی](#فارسی) | [English](#english) | [Deutsch](#deutsch) |\n\n'
md+=data['date']+' — Europe/Berlin\n\n'
for l,name in [('fa','فارسی'),('en','English'),('de','Deutsch')]:
 md+='## '+name+'\n\n'
 for i,pg in enumerate(data['pages'],1):
  md+=f'### {i}. {txt(pg["title"],l)}\n\n'+''.join(block_md(b,l)+'\n' for b in pg['blocks'])
 md+='<!-- Technical tracking IDs remain defined in GDD-Technical-2026-11-30.md; preserved registry: '+', '.join(f'GDD-{i:02}' for i in range(1,84))+' -->\n\n'
md+='<!-- Maintenance source: Presentation/content.json; renderer: ../Tools/Documentation/generate_gdd.py. -->\n'
md+='\n[Game stages](GameStages.md)\n'
(D/'GDD.md').write_text(md)
print('\n'.join(files))
print(f'GDD.md: trilingual, {len(data["pages"])} sections per language; archived technical registry preserved.')

# Export PDFs on every normal build, so updating the editorial source cannot
# silently leave a preceding PDF beside freshly generated Markdown and HTML.
browser=os.environ.get('GDD_BROWSER') or shutil.which('chromium') or shutil.which('google-chrome') or '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome'
if not Path(browser).is_file(): raise SystemExit('Chrome/Chromium is required for PDF export. Set GDD_BROWSER to its executable; PDF outputs have not been refreshed.')
def export_pdf(language):
 source=D/f'GDD-{language}.html'
 with tempfile.TemporaryDirectory(prefix=f'deutschroom-gdd-{language}-') as temp:
  temp=Path(temp); pdf=temp/'output.pdf'
  cmd=[browser,'--headless','--disable-gpu','--no-sandbox','--disable-background-networking','--disable-sync','--no-first-run',
       '--no-pdf-header-footer','--allow-file-access-from-files',f'--user-data-dir={temp/"profile"}',
       '--virtual-time-budget=3000',f'--print-to-pdf={pdf}','--dump-dom',source.as_uri()]
  result=subprocess.run(cmd,capture_output=True,text=True,timeout=60)
  if result.returncode or not pdf.exists() or pdf.stat().st_size<10000:
   raise RuntimeError(f'{language}: PDF export failed; no success manifest written. '+result.stderr[-600:])
  match=re.search(r'data-layout="([^"]+)"',result.stdout)
  if not match: raise RuntimeError(f'{language}: layout report missing')
  layout=json.loads(html.unescape(match[1]))
  problems=[page['id'] for page in layout if page['overlap'] or page['overflow']]
  if len(layout)!=len(data['pages'])+2 or problems:
   raise RuntimeError(f'{language}: document layout requires correction: {problems}')
  # Replace the canonical PDF only after successful export and layout checking.
  staged=D/f'.GDD-{language}.pdf.tmp'
  shutil.copyfile(pdf,staged);staged.replace(D/f'GDD-{language}.pdf')
 return language,len(layout)
with ThreadPoolExecutor(max_workers=3) as pool:
 for language,count in pool.map(export_pdf,data['languages']): print(f'PDF {language}: {count} pages; layout passed.')
# Retain old entry points as links, never separate potentially stale copies.
for language in data['languages']:
 for suffix in ('html','pdf'):
  legacy=OUT/f'DeutschRoom-GDD-{language}.{suffix}'
  target=f'../GDD-{language}.{suffix}'
  if legacy.is_symlink() and os.readlink(legacy)==target: continue
  if legacy.exists() or legacy.is_symlink(): legacy.unlink()
  legacy.symlink_to(target)
inputs=[Path(__file__),OUT/'content.json',R/'Assets/Resources/Lessons/IntroA11.json',brand_path,
        R/'Tools/Localization/Fonts/NotoNaskhArabic-Regular.ttf',R/'Tools/Localization/Fonts/NotoSans-Regular.ttf']
inputs.extend(D/'VisualReview'/f for f in ('kitchen-after.png','living-room-after.png','bedroom-1-after.png','bathroom-after.png','kitchen-final-tools-after.png','clarity-Loeffel_Spoon-after.png'))
outputs=[D/'GDD.md']+[D/f'GDD-{l}.{ext}' for l in data['languages'] for ext in ('html','pdf')]
manifest={'date':data['date'],'pagesPerEdition':len(data['pages'])+2,
          'inputs':{str(path.relative_to(R)):digest(path) for path in inputs},
          'outputs':{str(path.relative_to(R)):digest(path) for path in outputs}}
manifest_path.write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n')
print('All latest GDD editions are in Documentation; freshness manifest updated.')
