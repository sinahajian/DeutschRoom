"""Generate the privacy policy page for public web hosting."""
from pathlib import Path
import argparse, html, json

root = Path(__file__).resolve().parents[2]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--check', action='store_true')
args = parser.parse_args()
source = root / 'Documentation/Privacy/policy.json'
data = json.loads(source.read_text())
body = ''
for section in data['sections']:
    body += '<section><h2>' + html.escape(section['heading']) + '</h2>'
    for paragraph in section['paragraphs']:
        body += '<p>' + html.escape(paragraph) + '</p>'
    body += '</section>\n'
page = '''<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>DeutschRoom Privacy Policy</title>
<meta name="description" content="Privacy policy for the DeutschRoom German-learning app, including local progress, update checks and Unity Diagnostics.">
<style>
:root{color-scheme:light dark}*{box-sizing:border-box}body{margin:0;background:#f4f8f7;color:#18323c;font:17px/1.75 system-ui,sans-serif}main{max-width:860px;margin:32px auto;padding:32px;background:#fff;border-radius:16px}h1{font-size:2rem;line-height:1.2}h2{font-size:1.25rem;color:#126e70;margin-top:2rem}p{overflow-wrap:anywhere}.meta{color:#516974}a{color:#126e70}@media(max-width:600px){main{margin:0;padding:24px 18px;border-radius:0}}@media(prefers-color-scheme:dark){body{background:#101b22;color:#e0eaea}main{background:#192b34}h2,a{color:#9ae2ca}.meta{color:#b4caca}}
</style></head><body><main><header><p>DEUTSCHROOM</p><h1>Privacy Policy</h1><p class="meta">Last updated: DATE<br>App: com.Sinahm.DeutschRoom</p></header>
BODY
<footer><p>Privacy contact: <a href="mailto:sina@sinahm.de">sina@sinahm.de</a> · <a href="https://sinahm.de/en/impressum">Legal notice</a></p></footer>
</main></body></html>
'''.replace('DATE', html.escape(data['date'])).replace('BODY', body)
outputs = {
    root / 'Documentation/Privacy/deutschroom-privacy.html': page,
}
for path, value in outputs.items():
    if args.check:
        if not path.is_file() or path.read_text() != value:
            raise SystemExit('Privacy policy requires regeneration: ' + str(path))
    else:
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(value)
print('PASS: public HTML matches policy.json.' if args.check else 'Generated public HTML privacy policy.')
