# DeutschRoom — Game Design Document

[فارسی](#فارسی) · [English](#english) · [Deutsch](#deutsch)

<img src="../Assets/Art/Branding/DeutschRoom-icon.png" width="112" alt="DeutschRoom">

| Format / قالب | فارسی | English | Deutsch |
| --- | --- | --- | --- |
| PDF · ارائه / Share | [GDD-fa.pdf](GDD-fa.pdf) | [GDD-en.pdf](GDD-en.pdf) | [GDD-de.pdf](GDD-de.pdf) |
| HTML · نمایش رنگی / Read | [GDD-fa.html](GDD-fa.html) | [GDD-en.html](GDD-en.html) | [GDD-de.html](GDD-de.html) |
| Markdown · Git | [فارسی](#فارسی) | [English](#english) | [Deutsch](#deutsch) |

2026-12-23 — Europe/Berlin

## فارسی

### 1. بازی در یک نگاه

DeutschRoom یک بازی آموزشی سه‌بعدی اول‌شخص است که یادگیری آلمانی را به کارهای روزمرهٔ خانه پیوند می‌دهد. بازیکن واژه را می‌شنود، شیء را در محیط پیدا می‌کند و دستور را با یک عمل مشخص پاسخ می‌دهد.

| ویژگی | تعریف |
| --- | --- |
| گونه | بازی آموزشی، اکتشاف و تعامل با محیط |
| شیوهٔ بازی | تک‌نفره؛ اول‌شخص؛ پیشروی مرحله‌به‌مرحله |
| مخاطب | زبان‌آموزان آلمانی از ۷ سال به بالا؛ با تمرین دیداری، شنیداری و عملی |
| محیط | خانه‌ای مبله با آشپزخانه، پذیرایی، دو اتاق‌خواب، راهرو و حمام |
| کنترل | لمس روی گوشی؛ صفحه‌کلید و ماوس روی رایانه |

#### ایدهٔ مرکزی

خانه یک فرهنگ لغت قابل‌کاوش است. قاشق فقط واژه‌ای روی کارت نیست؛ روی میز یا داخل کشو قرار دارد، برداشته می‌شود و در جمله‌ای مانند «Nimm den Löffel.» معنا پیدا می‌کند. همین رابطهٔ واژه، مکان و عمل، پایهٔ تجربهٔ بازی است.

> هدف تجربه: بازیکن دستور آلمانی را بفهمد و نتیجهٔ فهم خود را در محیط ببیند.

### 2. اصول طراحی

تمرین‌ها از شناخت اشیا آغاز می‌شوند و به انتخاب زبانی، چیدمان و تصمیم‌گیری در موقعیت‌های خانگی می‌رسند. چهار اصل، این مسیر را یکپارچه نگه می‌دارند.

#### 01 · معنا در بافت

نام‌ها همراه حرف تعریف و در کنار شیء واقعیِ محیط ارائه می‌شوند؛ مانند der Löffel، die Gabel و das Messer.

#### 02 · فهم از راه عمل

برداشتن، گذاشتن، بازکردن و تغییر وضعیت، پاسخ عملی به دستور هستند. بازیکن پیش از پاسخ زبانی، کار خواسته‌شده را انجام می‌دهد.

#### 03 · بازخورد قابل اصلاح

با انجام عمل درست، شمارهٔ وظیفه جلو می‌رود و دستور بعدی نمایش داده می‌شود. خطا توضیحی قابل‌فهم دارد و فرصت اصلاح باقی می‌ماند؛ پاسخ اشتباه پیشرفت را پاک نمی‌کند.

#### 04 · کمک به اندازهٔ نیاز

تکرار دستور، شنیدن نام، ترجمه و نقشه در دسترس‌اند. در تمرین‌های مرور، راهنمای هدف با درخواست بازیکن آشکار می‌شود.

#### انگیزهٔ پیشروی

پیشرفت از طریق شمارهٔ وظیفه، بازخورد روشن و گسترش تدریجی مسئولیت بازیکن دیده می‌شود: ابتدا یک وسیله، سپس چند عمل مرتبط و در پایان تصمیمی بر اساس دستورها و اطلاعات یک موقعیت. تمرین آزاد پس از پایان مسیر، خانه را برای مرور واژگان در دسترس نگه می‌دارد.

### 3. مسیر تجربهٔ بازیکن

هنگام شروع، اگر اینترنت وصل باشد نسخه آنلاین بررسی می‌شود؛ سپس خانه آماده و منو باز می‌شود. به‌روزرسانی اجباری بازی را متوقف می‌کند: «Update öffnen» را لمس یا کلیک کنید، نصب کنید و «Erneut prüfen» را بزنید. به‌روزرسانی اختیاری با «Update öffnen» نصب یا با «Später» رد می‌شود. بدون اینترنت یا با پاسخ نامعتبر، پیامی نمایش داده نمی‌شود و بازی عادی شروع می‌شود.

1. **انتخاب زبان** — فارسی، انگلیسی، عربی یا اوکراینی برای راهنما و ترجمه
2. **قدم‌های اول** — هفت قدم: نگاه به اطراف، راه‌رفتن، یافتن و نام‌شنیدن قاشق، برداشتن، چرخاندن و گذاشتن
3. **شروع مسیر درسی** — خواندن یا شنیدن دستور و انجام نخستین وظیفه با قاشق
4. **تمرین و گسترش** — شناخت اشیا، مرور، دستور زبان و موقعیت‌های ترکیبی
5. **ادامه یا مرور آزاد** — ادامهٔ مسیر ذخیره‌شده؛ تمرین آزاد پس از پایان

#### چرخهٔ اصلی هر وظیفه

> دستور ← مشاهده و جست‌وجو ← عمل ← پاسخ در صورت درخواست ← بازخورد ← وظیفهٔ بعد

بازیکن می‌تواند دستور فعلی را دوباره بشنود. اگر عمل انجام‌شده با هدف تمرین مطابقت نداشته باشد، همان وظیفه ادامه پیدا می‌کند. آموزش، ترجمه و مشاهدهٔ راهنما به‌تنهایی وظیفه را کامل نمی‌کنند.

### 4. خانه؛ فضای بازی و یادگیری

اتاق‌ها با راهروی مشترک به هم متصل‌اند. هر فضا، گروهی از واژگان و رفتارهای روزمره را به تمرین وارد می‌کند؛ بازیکن برای فهم دستور، هم به زبان و هم به محیط توجه می‌کند.

![آشپزخانه · ظروف، خوراکی‌ها، کابینت و وسایل](VisualReview/kitchen-after.png)

![پذیرایی · نشیمن، روشنایی و وسایل خانه](VisualReview/living-room-after.png)

![اتاق‌خواب‌ها · خواب، نگهداری و مطالعه](VisualReview/bedroom-1-after.png)

![حمام · بهداشت، شست‌وشو و نظافت](VisualReview/bathroom-after.png)

خانه ۵۳ شیء قابل حمل شامل ظروف، ابزار و خوراکی، و ۷۹ هدف ثابت شامل مبلمان و تجهیزات دارد. اجزای برچسب‌دار نیز نام مستقل دارند. نزدیک پنجره، اشیای قابل‌دیدنِ باغ را از پشت شیشه با دوبار لمس/کلیک یا ANHÖREN / F نام بشنوید؛ قابل برداشتن نیستند و وظیفه‌ای اضافه نمی‌کنند.

ساعت دیواری راهرو زمان محلی دستگاه کاربر را خودکار نشان می‌دهد؛ تنظیم یا لمس لازم نیست. با بازگشت به بازی نیز با زمان دستگاه هماهنگ می‌شود. خواندن ساعت وظیفه‌ای را کامل نمی‌کند.

### 5. مکانیک‌ها و کنترل‌ها

علامت مرکز صفحه برای هدف‌گیری است. دکمهٔ تعامل بر اساس شیء روبه‌رو، برداشتن یا استفاده را پیشنهاد می‌دهد. بازیکن در هر لحظه یک وسیله حمل می‌کند؛ گرفتن وسیله و حرکت دست به‌صورت خودکار انجام می‌شوند.

| عمل | گوشی | رایانه |
| --- | --- | --- |
| حرکت و نگاه | جوی‌استیک چپ؛ کشیدن سمت راست | WASD؛ حرکت ماوس |
| برداشتن / استفاده | AUFHEBEN / BENUTZEN | E |
| شنیدن نام شیء | دوبار لمس همان شیء یا ANHÖREN | دوبار کلیک روی شیء یا F |
| نام جزء | DETAIL | Shift + F |
| گذاشتن / چرخاندن | ABLEGEN / DREHEN | G / R |
| نشستن / درازکشیدن | پایین بکشید و کمی نگه دارید؛ برای حالت بعد رها و تکرار کنید | C |
| بلندشدن | بالا کشیدن و نگه‌داشتن؛ یا AUFSTEHEN بالای جوی‌استیک | X برای یک حالت بالاتر |
| نقشه / توقف | لمس نقشه / منو | کلیک نقشه / Esc |

#### قواعد تعامل

برای تعامل نزدیک شیء و روبه‌روی آن باشید. درها و کشوها باز و بسته می‌شوند. وسیله روی سطح رو به بالای نزدیک گذاشته می‌شود؛ برای قفسهٔ بلند، لبهٔ همان طبقه را هدف بگیرید. چرخش ۴۵ درجه است. درازکشیدن روی شکم با نگاه رو به جلو است؛ بلندشدن فضای خالی می‌خواهد. شنیدن نام دستگیره، بازکردن درِ آن را مختل نمی‌کند.

شیرهای سینک و دوش با BENUTZEN یا E باز و بسته می‌شوند. آب سینک با صدای جریان بالا می‌رود؛ بستن شیر صدا را قطع و آب را تخلیه می‌کند. دوش قطره می‌پاشد و آب در سینی جمع می‌شود؛ با بستن تخلیه می‌شود. توقف، صدا و حرکت آب را متوقف می‌کند. با همان دکمه فلاش بزنید و تا پایان صبر کنید؛ درپوش جداگانه باز می‌شود. پیشروی به عمل وظیفه وابسته است. درهای اتاق و مایکروویو هنگام بازشدن صدا دارند.

### 6. ساختار مسیر آموزشی

مسیر آموزشی از آشنایی با اشیا به فهم جمله، رابطهٔ مکانی و مدیریت موقعیت‌های چندمرحله‌ای می‌رسد. نام‌گذاری A1.1 تا C1.2 برای دسته‌بندی داخلی محتوا به کار می‌رود.

| بخش محتوا | شمارهٔ وظایف | تعداد | محور تمرین |
| --- | --- | --- | --- |
| A1.1 | 1–60 | 60 | اشیای قابل حمل و شروع شناخت تجهیزات |
| A1.2 | 61–139 | 79 | شناخت تجهیزات و مرور اولیه |
| A2.1 | 140–198 | 59 | بازیابی واژه از سرنخ کاربردی |
| A2.2 | 199–238 | 40 | حرف تعریف، مفعولی و نفی |
| B1.1 | 239–278 | 40 | جمع، جهت و مکان، مالکیت |
| B1.2 | 279–318 | 40 | موصولی و عمل‌های ترکیبی |
| B2.1 | 319–338 | 20 | ترتیب عمل و شرط‌های موقعیت |
| B2.2 | 339–358 | 20 | تصمیم‌های روشن و منابع خانه |
| C1.1 | 359–378 | 20 | خواندن و تحلیل پرونده‌های E و M |
| C1.2 | 379–428 | 50 | توافق، اطلاعات تازه و تحویل خانه |

#### منطق ترتیب

ابتدا ۵۳ شیء قابل حمل و سپس ۷۹ هدف ثابت معرفی می‌شوند. تمرین‌های بعدی، همان واژه‌ها و اشیا را در مرور، دستور زبان و موقعیت‌های تازه به کار می‌گیرند. نخستین وظیفه برداشتن قاشق است؛ پایان مسیر، جمع‌بندی یک موقعیت تحویل خانه است.

> شماره‌های جدول، شمارهٔ قابل‌مشاهدهٔ وظایف برای بازیکن هستند.

### 7. چهار قالب تمرین

هر وظیفه یک هدف مشخص دارد. در تمرین‌های ترکیبی، انجام عمل و انتخاب پاسخ درست با هم بررسی می‌شوند؛ صرف دیدن شیء یا پاسخ‌دادن بدون عمل کافی نیست.

#### 106 · برداشتن

وسیلهٔ خواسته‌شده پیدا و واقعاً برداشته می‌شود. این قالب، فهم دستور و تشخیص نام شیء را با عمل پیوند می‌دهد.

#### 92 · شناسایی

هدف مشخص پیدا و نام آن از راه شناسایی شنیده یا دیده می‌شود. برای وسیلهٔ ثابت، برداشتن لازم نیست.

#### 90 · دستور زبان

پس از عمل خواسته‌شده، صورت زبانی مناسب از بین گزینه‌ها انتخاب می‌شود؛ مانند حرف تعریف، جمع یا رابطهٔ مکانی.

#### 140 · موقعیت ترکیبی

چند عمل یا وضعیت مرتبط اجرا و پاسخ مناسب موقعیت انتخاب می‌شود؛ مانند آماده‌کردن میز یا تحویل خانه.

#### پذیرش پاسخ و بازخورد

عمل باید به هدف همان وظیفه مربوط باشد. در سناریوها، ترتیب اقدام، پایان حرکت وسیله، وضعیت نهایی یا پرهیز از یک عمل می‌تواند جزو شرط تکمیل باشد. پاسخ اشتباه یا تعامل نامرتبط، وظیفه را جلو نمی‌برد. شمارهٔ تازهٔ وظیفه و دستور بعدی، تکمیل را نشان می‌دهند؛ پیام خطا امکان اصلاح می‌دهد و پاسخ درست را لو نمی‌دهد.

### 8. نمونهٔ کامل یک تمرین

**der Löffel — قاشق**

1. **دستور** — Nimm den Löffel. — قاشق را بردارید.
2. **جست‌وجو** — بازیکن به میز نزدیک می‌شود و قاشق را از وسایل اطراف تشخیص می‌دهد.
3. **تعامل** — با AUFHEBEN یا E، قاشق در دست قرار می‌گیرد.
4. **بازخورد** — شمارهٔ وظیفه جلو می‌رود و دستور بعدی نمایش داده و قابل شنیدن می‌شود.

#### گسترش همان واژه در مسیر

قاشق در ادامه فقط یک نام حفظ‌شده نیست. بازیکن آن را از روی کاربرد پیدا می‌کند، با «den Löffel» در جمله روبه‌رو می‌شود و آن را کنار چنگال در محدودهٔ مشخص می‌گذارد. تکرار واژه در عمل‌های متفاوت، میان نام شیء، حرف تعریف و ساخت جمله ارتباط برقرار می‌کند.

> واژهٔ هدف: der Löffel  ·  صورت جمله: den Löffel  ·  عمل: برداشتن

### 9. دستور زبان در محیط

تمرین دستور زبان از اشیای آشنا استفاده می‌کند. بازیکن ابتدا عمل مرتبط را انجام می‌دهد و سپس صورت مناسب را انتخاب می‌کند؛ به این ترتیب، پرسش زبانی از موقعیت جدا نمی‌شود.

| موضوع | نمونهٔ موجود در بازی |
| --- | --- |
| حرف تعریف در صورت پایه | … Löffel → der |
| حرف تعریف معین در مفعولی | Ich nehme … Messer. → das |
| حرف تعریف نامعین | Ich brauche … Glas. → ein |
| نفی | Ich brauche … Apfel. → keinen |
| جمع | das Ei → die Eier |
| جهت و مکان | neben die Gabel / neben der Gabel |
| مالکیت | Ich nehme … Messer. → ihr |
| ضمیر موصولی | Das ist das Glas, … auf der Karte zu sehen ist. → das |

#### منطق تمرین مکانی

محدودهٔ علامت‌گذاری‌شده روی میز، محل عمل را روشن می‌کند. وقتی دستور گذاشتن قاشق کنار چنگال است، قرارگیری واقعی بررسی می‌شود؛ سپس پرسش میان جهت حرکت و محل قرارگیری تمایز می‌گذارد. بازیکن تفاوت «کجا بگذارم؟» و «کجاست؟» را هم در محیط و هم در جمله می‌بیند.

### 10. موقعیت‌ها و پرونده‌های خواندنی

در بخش‌های ترکیبی، بازیکن از انجام یک دستور منفرد به دنبال‌کردن چند شرط می‌رسد: میز را آماده کند، وسیله‌ای را در جای درست بگذارد، دستگاهی را تغییر وضعیت دهد یا پیش از تصمیم، اطلاعات تازه بخواهد.

#### E · آسایش و منابع

تفکیک استفادهٔ لازم از روشن‌ماندن بی‌دلیل؛ تصمیم دربارهٔ چراغ مطالعه، آب و هود بر اساس اطلاعات موجود.

#### M · مشاهده و شکایت

تفاوت میان مشاهده، برداشت شخصی و علت اثبات‌شده؛ انتخاب گزارشی روشن دربارهٔ درها، آب و تجهیزات.

#### W · توافق هم‌خانه‌ها

رعایت نیازهای متفاوت ساکنان، روشن‌کردن استثناها و بازگشت به وضعیت مورد توافق پس از پایان نیاز.

#### H · تحویل خانه

ترکیب چند پیام، تشخیص اطلاعات جدیدتر و تنظیم وضعیت نهایی خانه مطابق آخرین تأیید.

چهار پرونده در مجموع ۱۶ صفحهٔ آلمانی دارند و قابل خواندن و شنیدن‌اند. در وظایف مرتبط، تأیید خواندن، انتخاب پرسش روشن‌کننده، اجرای عمل و انتخاب پاسخ مناسب به هم متصل می‌شوند. موقعیت‌ها با چیدمان آغاز مشخص عرضه می‌شوند تا هر تمرین هدف روشنی داشته باشد.

### 11. رابط و راهنمای بازیکن

*طرح شماتیک رابط؛ برای توضیح جای عناصر*

کارت کوچک وظیفه در بالای راست، شماره و امکان تکرار دستور را نگه می‌دارد. دستور آلمانی و ترجمهٔ انتخابی در یک اعلان موقت نمایش داده می‌شوند. متن بلند قابل پیمایش است؛ نگه‌داشتن انگشت یا Alt و اشاره‌گر، فرصت خواندن پیام را حفظ می‌کند.

| ابزار | زمان نمایش |
| --- | --- |
| حرکت، نگاه و منو | از ابتدای بازی |
| شنیدن نام | پس از تکمیل یک وظیفه؛ برای هدف قابل شناسایی |
| نقشه | پس از تکمیل سه وظیفه |
| جزئیات | پس از تکمیل پنج وظیفه؛ برای جزء نام‌دار |
| گذاشتن و چرخاندن | هنگام حمل وسیله و امکان انجام عمل |

نقشه را برای دیدن جای بازیکن، جهت نگاه، مسیر طلایی و فاصله بزرگ کنید. در مرورها «Ziel zeigen» یا H راهنما را آشکار می‌کند. Menu گزینه‌های Pause و موسیقی را باز می‌کند؛ لمس یا کلیک بیرون گزینه‌ها فقط آن را می‌بندد. Pause به آموزش، تنظیمات و ادامهٔ بازی می‌رسد. پیام نزدیک‌شدن با لمس بیرون بسته می‌شود.

### 12. راهنمای پیدا کردن هدف

اگر پیدا کردن وسیله سخت شد، راهنمای نقشه نمونهٔ خواسته‌شده را آبی می‌کند؛ حتی وقتی پشت درِ کابینت یا دیوار باشد. بازیکن همچنان خودش مسیر را طی می‌کند و کار درس را انجام می‌دهد.

1. **بازکردن نقشه** — روی نقشه بزنید؛ در رایانه برای کلیک روی نقشه Alt را نگه دارید.
2. **انتخاب راهنما** — دکمهٔ «راهنما» را بزنید. نقشه بسته می‌شود و هدف با رنگ آبی مشخص می‌شود.
3. **دنبال‌کردن نشان آبی** — اتاق، فاصله و جهت هدف را ببینید. اگر درِ بسته در مسیر باشد، در نیز آبی می‌شود و راهنما بازکردن آن را توضیح می‌دهد.
4. **انجام دستور** — به هدف نزدیک شوید و همان عمل خواسته‌شده در درس را انجام دهید. برای خاموش‌کردن راهنما، نقشه را باز و «خاموش‌کردن راهنما» را بزنید.

> در مرورها هدف فقط با درخواست کمک آشکار می‌شود. راهنمای آبی با وظیفهٔ بعد خاموش می‌شود؛ پاسخ سؤال را نشان نمی‌دهد و کاری را خودکار انجام نمی‌دهد.

در تمرین گذاشتن، نشان آبی محل بعدی را مشخص می‌کند. در بخش‌های خواندن یا پاسخ‌دادن که هدف فیزیکی ندارند، راهنما به دستور همان بخش ارجاع می‌دهد.

### 13. صدا، زبان و خوانایی

زبان درس آلمانی است. زبان راهنما به بازیکن کمک می‌کند دستور و کنترل‌ها را بفهمد؛ این کمک از پاسخ‌دادن و انجام عمل جدا می‌ماند.

#### DE · گویندگی آلمانی

نام‌ها با حرف تعریف، دستورها و بازخوردهای آموزشی با صدای آلمانی پخش می‌شوند. فایل‌های صوتی همراه بازی‌اند و پخش به اینترنت نیاز ندارد.

#### 4 · چهار زبان راهنما

فارسی، انگلیسی، عربی و اوکراینی برای آموزش و ترجمهٔ دستورها انتخاب می‌شوند. زبان و نمایش ترجمه از تنظیمات قابل تغییرند.

#### Aa · متن و فرصت خواندن

حالت فقط متن، فقط صدا و هر دو قابل انتخاب است. متن‌های بلند پیمایش دارند؛ چیدمان فارسی و عربی راست‌به‌چپ است.

#### ♪ · کنترل شنیداری

بلندی گوینده، تست صدا و گزینهٔ «صدا نمی‌شنوم» در دسترس‌اند. موسیقی از منو با برچسب خوانای «موسیقی: روشن / خاموش» جدا کنترل می‌شود و هنگام گفتار آرام‌تر است.

نمایش دوزبانه در آغاز فعال است. پس از هر ۵۰ وظیفهٔ تکمیل‌شده تا ۴۰۰، بازی دوباره دربارهٔ ادامه با ترجمه می‌پرسد؛ بازیکن در هر زمان می‌تواند از تنظیمات آن را تغییر دهد. ترجمهٔ راهنما پاسخ صحیح را نشان نمی‌دهد و به‌تنهایی پیشرفت ایجاد نمی‌کند.

هر قدم هنگام راه‌رفتن یا دویدن یک صدای کوتاه دارد؛ ایستادن، گیرکردن به مانع، توقف بازی، نشستن و درازکشیدن صدا را قطع می‌کند. درهای اتاق، یخچال، کابینت، کمد و کشوها افکت بازوبسته‌شدن دارند؛ درِ مایکروویو و لباس‌شویی از صداهای مشترک استفاده می‌کنند. کلید چراغ با عمل بازیکن کلیک می‌کند و هود و دوش فقط هنگام روشن‌بودن صدا دارند. این افکت‌ها با توقف بازی متوقف می‌شوند و وظیفه‌ای را کامل نمی‌کنند.

### 14. هویت بصری و حس حضور

![ابزار و سطوح آشپزخانه؛ تصویر واقعی از محیط بازی](VisualReview/kitchen-final-tools-after.png)

#### محیط و متریال

چوب، پارچه، فلز، کاشی، نور گرم و رنگ‌های ملایم، فضاها را متمایز می‌کنند؛ ظروف و ابزار از فاصلهٔ معمول بازی قابل تشخیص‌اند. جزئیات به شناخت اشیا و مسیریابی کمک می‌کنند. نشان خانه/DE آیکون مشترک بازی و مرورگر است. چهار تابلو در پذیرایی، اتاق‌خواب‌ها و راهرو هستند؛ باغ شاهزاده و فردوسی قابل نام‌شنیدن و بدون وظیفه‌اند.

#### شخصیت و حرکت

دید اول‌شخص، بازیکن را در موقعیت انجام کار قرار می‌دهد. دست هنگام گرفتن وسیله دیده می‌شود؛ حرکت پاها با جهت حرکت هماهنگ است. نشستن و درازکشیدن، زاویهٔ مشاهدهٔ محیط را تغییر می‌دهند. آینهٔ حمام امکان دیدن شخصیت کامل را فراهم می‌کند.

> پالت رابط: سرمه‌ای برای سطح‌های خواندن، سبز نعناعی برای تأکید و مسیر طلایی برای راهنمای نقشه.

### 15. پیشرفت، داده و ساختار فنی

#### ذخیره و ادامه

پیشرفت وظایف و جای ذخیره‌شدهٔ اشیای قابل حمل روی همان دستگاه نگهداری می‌شوند. بازیکن از منو مسیر خود را ادامه می‌دهد. شروع دوباره به تأیید نیاز دارد. تنظیمات زبان، صدا و نمایش مستقل از پیشرفت درسی نگهداری می‌شوند. وضعیت درها و شیرها بخشی از ذخیرهٔ دائمی چیدمان نیست؛ سناریوها شرایط آغاز خود را اعمال می‌کنند.

#### معماری محتوا

| لایه | نقش |
| --- | --- |
| موتور و رندر | Unity 6 با URP؛ صحنهٔ شروع سبک و بارگذاری ناهمگام خانه |
| کنترل و تعامل | حرکت، نگاه، حالت بدن، شناسایی، برداشتن و گذاشتن |
| منطق پیشرفت | بررسی شرط هر وظیفه، فعال‌کردن تمرین بعد و نگهداری پیشرفت |
| داده‌های آموزشی | دستورها، گزینه‌ها، هدف‌ها و سناریوها در کاتالوگ‌های JSON |
| زبان و صدا | ترجمه‌های همراه بازی و فایل‌های ضبط‌شدهٔ گویندگی آلمانی |

#### معیار تجربهٔ درست

دستور، نام شیء، صدا و عمل باید به یک هدف اشاره کنند. تکمیل فقط با شرط همان وظیفه رخ می‌دهد. پاسخ نادرست، عمل نامرتبط و ابزار کمک باعث تکمیل نمی‌شوند. ادامهٔ بازی باید وظیفهٔ ذخیره‌شده را برگرداند. متن در اندازهٔ خوانا و کنترل‌ها در محدودهٔ امن صفحه قرار می‌گیرند.

> خروجی تجربه: فهم دستور آلمانی، انتخاب عمل درست و انتقال همان واژگان به موقعیت‌های تازهٔ خانه.

### 16. سیاست حریم خصوصی

در منوی اصلی «سیاست حریم خصوصی» را لمس یا کلیک کنید تا صفحهٔ sinahm.de در مرورگر باز شود. خواندن صفحه به اینترنت و در دسترس بودن صفحهٔ وب نیاز دارد. بازکردن پیوند پیشرفت یا پاسخ وظیفه را تغییر نمی‌دهد.

#### بازکردن و خواندن

هنگام بازی، Menu و سپس Pause را لمس کنید یا Escape را روی صفحه‌کلید بزنید. در منوی اصلی به پایین بروید و «سیاست حریم خصوصی» را انتخاب کنید. صفحه در مرورگر باز می‌شود؛ برای ادامهٔ بازی به اپ برگردید.

#### اطلاعاتی که توضیح داده می‌شوند

متن دربارهٔ ذخیرهٔ پیشرفت و تنظیمات روی دستگاه، درخواست آنلاین بررسی نسخه، داده‌های فنی Diagnostics فعال Unity، مدت نگهداری و راه تماس برای پرسش یا درخواست حریم خصوصی توضیح می‌دهد. صدای آموزشی ضبط‌شده است؛ خواندن سیاست یا شنیدن درس صدای شما را ضبط نمی‌کند.

<!-- Technical tracking IDs remain defined in GDD-Technical-2026-11-30.md; preserved registry: GDD-01, GDD-02, GDD-03, GDD-04, GDD-05, GDD-06, GDD-07, GDD-08, GDD-09, GDD-10, GDD-11, GDD-12, GDD-13, GDD-14, GDD-15, GDD-16, GDD-17, GDD-18, GDD-19, GDD-20, GDD-21, GDD-22, GDD-23, GDD-24, GDD-25, GDD-26, GDD-27, GDD-28, GDD-29, GDD-30, GDD-31, GDD-32, GDD-33, GDD-34, GDD-35, GDD-36, GDD-37, GDD-38, GDD-39, GDD-40, GDD-41, GDD-42, GDD-43, GDD-44, GDD-45, GDD-46, GDD-47, GDD-48, GDD-49, GDD-50, GDD-51, GDD-52, GDD-53, GDD-54, GDD-55, GDD-56, GDD-57, GDD-58, GDD-59, GDD-60, GDD-61, GDD-62, GDD-63, GDD-64, GDD-65, GDD-66, GDD-67, GDD-68, GDD-69, GDD-70, GDD-71, GDD-72, GDD-73, GDD-74, GDD-75, GDD-76, GDD-77, GDD-78, GDD-79, GDD-80, GDD-81, GDD-82, GDD-83 -->

## English

### 1. The game at a glance

DeutschRoom is a first-person 3D learning game that connects German to everyday activities at home. Players hear a word, find the object in its surroundings and respond to an instruction through a concrete action.

| Attribute | Description |
| --- | --- |
| Genre | Educational exploration and environmental interaction |
| Play format | Single player; first person; sequential progression |
| Audience | German learners aged 7 and above, using visual, listening and action-based practice |
| Setting | A furnished home with kitchen, living room, two bedrooms, hallway and bathroom |
| Controls | Touch on mobile; keyboard and mouse on desktop |

#### Central idea

The home is an explorable vocabulary space. A spoon is more than a word on a card: it sits on a table or inside a drawer, can be picked up and gives meaning to “Nimm den Löffel.” This connection between word, place and action defines the experience.

> Experience goal: understand a German instruction and see that understanding reflected in the environment.

### 2. Design principles

Practice starts with recognizing objects and develops into language choices, spatial arrangement and decisions in household situations. Four principles hold this journey together.

#### 01 · Meaning in context

Nouns appear with their articles alongside the corresponding in-game object: der Löffel, die Gabel and das Messer.

#### 02 · Understanding through action

Picking up, placing, opening and changing states are practical responses to instructions. Where required, players act before choosing a language answer.

#### 03 · Feedback that supports retrying

A completed action advances the task number and shows the next instruction. Errors provide understandable explanations and allow correction; a wrong answer does not erase progress.

#### 04 · Help when needed

Instruction replay, object names, translation and a map support practice. Review exercises reveal target guidance when the player requests it.

#### Motivation to continue

Progress is visible through task numbers, clear feedback and a growing scope of responsibility: one object first, then connected actions and finally decisions based on a situation’s instructions and information. Free practice keeps the home available for vocabulary review after the course.

### 3. The player journey

When online, startup checks the version, then prepares the home and opens the menu. A forced update blocks play: tap or click Update öffnen, install it, then choose Erneut prüfen. An optional update can be installed with Update öffnen or skipped with Später. Without internet or with an invalid response, no message appears and the game starts normally.

1. **Choose a language** — Persian, English, Arabic or Ukrainian for help and translation
2. **First steps guide** — Seven steps: look around, walk, find and hear the spoon, pick it up, turn it and put it back
3. **Begin the course** — Read or hear the instruction and complete the first spoon task
4. **Practise and expand** — Object recognition, review, grammar and integrated situations
5. **Resume or explore freely** — Continue saved progress; practise freely after completion

#### The core task loop

> Instruction → observe and search → act → answer when required → feedback → next task

Players can replay the current instruction. If an action does not match the objective, the task remains active. Viewing the tutorial, translation or guidance does not complete a task by itself.

### 4. The home as a learning space

Rooms connect through a shared hallway. Each space introduces vocabulary and everyday actions; understanding an instruction requires attention to both language and surroundings.

![Kitchen · tableware, food, cupboards and appliances](VisualReview/kitchen-after.png)

![Living room · seating, lighting and household objects](VisualReview/living-room-after.png)

![Bedrooms · sleep, storage and study](VisualReview/bedroom-1-after.png)

![Bathroom · hygiene, washing and cleaning](VisualReview/bathroom-after.png)

The home has 53 portable objects (tableware, tools and food) and 79 fixed targets (furniture and fixtures). Labelled parts have their own names. Near a window, double-tap/click visible garden objects or use ANHÖREN / F to name them through glass; they cannot be picked up and add no tasks.

The hallway wall clock automatically shows the local time of your device; no setting or tap is needed. It stays in sync when you return to the game. Reading the time does not complete a task.

### 5. Mechanics & controls

The centre mark supports aiming. The interaction button offers pickup or use according to the focused object. Players carry one object at a time; grip and hand movement are automatic.

| Action | Mobile | Desktop |
| --- | --- | --- |
| Move and look | Left joystick; drag on right | WASD; move mouse |
| Pick up / use | AUFHEBEN / BENUTZEN | E |
| Hear object name | Double-tap object or ANHÖREN | Double-click object or F |
| Identify a part | DETAIL | Shift + F |
| Place / rotate | ABLEGEN / DREHEN | G / R |
| Sit / lie down | Swipe down and hold briefly; release and repeat for the next posture | C |
| Get up | Swipe up and hold; or AUFSTEHEN above the joystick | X raises one posture |
| Map / pause | Tap map / menu | Click map / Esc |

#### Interaction rules

Interact near and facing the object. Doors and drawers open and close. Place on reachable upward-facing surfaces; for a high shelf, aim at its edge to place on top. Rotate in 45-degree steps. Lying is prone, looking forward; rising requires headroom. Naming a handle preserves its door-opening action.

Toggle sink taps and the shower mixer with BENUTZEN or E. Sink water rises with nearby flow sound; closing stops the sound and drains it. Shower spray collects in the tray and drains after closing. Pause freezes sound and water movement. Use the same button to flush and wait for completion; the lid opens separately. Progression requires the task’s action. Room and microwave doors sound when opening.

### 6. Curriculum structure

The course develops from object familiarity into sentence comprehension, spatial relations and multi-step situations. Labels from A1.1 to C1.2 organize the content internally.

| Content band | Task numbers | Count | Practice focus |
| --- | --- | --- | --- |
| A1.1 | 1–60 | 60 | Portable objects and first fixtures |
| A1.2 | 61–139 | 79 | Fixed targets and initial review |
| A2.1 | 140–198 | 59 | Recall from functional clues |
| A2.2 | 199–238 | 40 | Articles, accusative and negation |
| B1.1 | 239–278 | 40 | Plural, spatial relations and possession |
| B1.2 | 279–318 | 40 | Relative forms and combined actions |
| B2.1 | 319–338 | 20 | Action order and situation conditions |
| B2.2 | 339–358 | 20 | Precise decisions and household resources |
| C1.1 | 359–378 | 20 | Reading and interpreting cases E and M |
| C1.2 | 379–428 | 50 | Agreements, updates and home handover |

#### Sequence logic

The course first introduces 53 portable objects and then 79 fixed targets. Later tasks reuse these words and objects in reviews, grammar and new situations. The first task is picking up the spoon; the course concludes with an integrated home-handover situation.

> The table uses the task numbers displayed to the player.

### 7. Four exercise formats

Each task has a clear objective. Combined exercises check both the required action and the correct answer; seeing the object or answering without acting is insufficient.

#### 106 · Pickup

Find and actually pick up the requested object. This format links instruction comprehension and object recognition to action.

#### 92 · Identification

Find the specific target and hear or see its name through identification. Fixed objects do not need to be picked up.

#### 90 · Grammar

After the required action, select the appropriate language form, such as an article, plural or spatial relation.

#### 140 · Integrated situation

Complete connected actions or states and choose the response that fits the situation, such as setting a table or handing over the home.

#### Answer acceptance & feedback

The action must concern the task’s actual target. Scenarios may require a particular order, settled movement, final states or avoiding an action. Wrong answers and unrelated interactions do not advance the course. The updated task number and next instruction show completion; error feedback allows correction without disclosing the answer.

### 8. A complete exercise example

**der Löffel — Spoon**

1. **Instruction** — Nimm den Löffel. — Pick up the spoon.
2. **Search** — The player approaches the table and distinguishes the spoon from nearby objects.
3. **Interaction** — AUFHEBEN or E places the spoon in the hand.
4. **Feedback** — The task number advances and the next instruction appears and can be heard.

#### Reusing the word later

Later, the spoon becomes more than a memorized noun. Players locate it from a functional clue, encounter “den Löffel” in a sentence and place it beside a fork in a marked zone. Reusing the word across actions connects the noun, its article and sentence structure.

> Target noun: der Löffel  ·  Sentence form: den Löffel  ·  Action: pickup

### 9. Grammar in the environment

Grammar exercises use familiar objects. Players first perform the related action and then choose the appropriate form, keeping the language question connected to its situation.

| Topic | In-game example |
| --- | --- |
| Basic article | … Löffel → der |
| Definite accusative article | Ich nehme … Messer. → das |
| Indefinite article | Ich brauche … Glas. → ein |
| Negation | Ich brauche … Apfel. → keinen |
| Plural | das Ei → die Eier |
| Direction and location | neben die Gabel / neben der Gabel |
| Possession | Ich nehme … Messer. → ihr |
| Relative pronoun | Das ist das Glas, … auf der Karte zu sehen ist. → das |

#### Spatial exercise logic

A marked tabletop zone makes the action location clear. When asked to place a spoon beside a fork, the actual placement is checked; the language question then distinguishes movement towards a position from the resulting location. Players experience “where to?” and “where?” in both space and sentence.

### 10. Situations & reading cases

Integrated tasks move beyond a single instruction towards several conditions: prepare a table, place an object correctly, change a device state or request updated information before deciding.

#### E · Comfort & resources

Distinguish necessary use from forgotten operation; decide about reading light, water and extractor hood from available information.

#### M · Observation & complaint

Separate observation, personal interpretation and established cause; select a clear report about doors, water and equipment.

#### W · Shared-home agreement

Respect different residents’ needs, clarify exceptions and restore the agreed state when the need ends.

#### H · Home handover

Combine messages, identify updated information and set the home’s final state according to the latest confirmation.

The four cases contain 16 German pages in total and can be read and heard. Related tasks connect reading acknowledgement, clarification-question selection, action and an appropriate response. Each situation starts from a defined arrangement so that the objective stays clear.

### 11. Interface & player guidance

*Interface schematic showing the role and position of elements*

The small task card at the top right shows the number and provides instruction replay. German and the selected translation appear together in a temporary notice. Long text scrolls; holding a finger or Alt with the pointer preserves reading time.

| Tool | When it appears |
| --- | --- |
| Movement, look and menu | From the beginning |
| Name listening | After one completion, for an identifiable target |
| Map | After three completions |
| Details | After five completions, for a named part |
| Place and rotate | When carrying and the action is available |

Enlarge the minimap for position, facing, gold route and distance. In reviews, “Ziel zeigen” or H reveals guidance. Menu opens Pause and music controls; tapping or clicking outside those options only closes it. Pause opens tutorials, settings and resuming play. Tap outside a move-closer message to dismiss it.

### 12. Finding the target

If finding an object is difficult, map help highlights the requested instance in blue, even behind a cupboard door or wall. Players still navigate and perform the lesson action themselves.

1. **Open the map** — Tap the map; on desktop hold Alt to click it.
2. **Choose Help** — Select Help. The map closes and the target is highlighted in blue.
3. **Follow the blue mark** — Use the room, distance and direction. When a closed door blocks access, it is also marked blue and the guide explains opening it.
4. **Carry out the instruction** — Approach the target and perform the lesson action. Open the map and choose Hide help to turn guidance off.

> Review targets are revealed only on request. Blue guidance resets at the next task; it does not reveal question answers or perform actions automatically.

For placement, a blue marker shows the next destination. Reading or answer steps without a physical target refer players back to that step’s instruction.

### 13. Audio, language & readability

The lesson language is German. The support language helps players understand instructions and controls; it remains separate from answering and acting.

#### DE · German narration

Names with articles, instructions and learning feedback use German narration. Audio files are bundled with the game and play without an internet connection.

#### 4 · Four support languages

Persian, English, Arabic and Ukrainian support tutorials and instruction translations. Language and translation visibility can be changed in settings.

#### Aa · Text and reading time

Choose text only, voice only or both. Long text can be scrolled; Persian and Arabic use right-to-left layout.

#### ♪ · Audio controls

Narration volume, a sound test and “I cannot hear” are available. Music is controlled separately in the menu with a readable Music on / off label and becomes quieter during speech.

Bilingual display starts enabled. After each 50 completed tasks through 400, the game asks again about continuing with translation; players can change this in settings at any time. Help translations do not disclose the correct answer or create progress on their own.

Each walking or running footfall plays one short sound; stationary, blocked, paused, sitting or lying movement is silent. Room doors, the fridge, cabinets, wardrobes and drawers have opening/closing effects; microwave and washer doors share their sounds. Light switches click on manual use and the hood and shower loop only while on. These effects pause with the game and never complete tasks.

### 14. Visual identity & presence

![Kitchen tools and surfaces; an actual in-engine view](VisualReview/kitchen-final-tools-after.png)

#### Environment & materials

Wood, fabric, metal, tile, warm light and restrained colours distinguish the rooms. Tools remain recognizable at ordinary distances; detail supports recognition and navigation. The house/DE icon is shared by game exports and browser tabs. Four photographs decorate the living room, bedrooms and hallway; the Shazdeh Garden and Ferdowsi pictures can be named without adding tasks.

#### Character & movement

First-person view puts players in the role of carrying out the task. The hand is visible while holding an object; foot movement follows travel direction. Sitting and lying change the viewpoint. The bathroom mirror provides a view of the full character.

> Interface palette: deep blue for reading surfaces, mint for emphasis and gold for map guidance.

### 15. Progress, data & technical structure

#### Saving & resuming

Task progress and saved portable-object positions are stored on the same device. Players resume from the menu; restarting requires confirmation. Language, audio and presentation preferences are stored independently of course progress. Door and tap states are not part of permanent layout saving; scenarios apply their own starting conditions.

#### Content architecture

| Layer | Role |
| --- | --- |
| Engine and rendering | Unity 6 with URP; a lightweight startup scene asynchronously loads the 3D home |
| Controls and interaction | Movement, look, posture, identification, pickup and placement |
| Progression logic | Check task conditions, activate the next task and retain progress |
| Learning data | Instructions, choices, targets and scenarios in JSON catalogs |
| Language and audio | Bundled translations and German narration files |

#### Experience acceptance criteria

Instruction, object name, narration and action must refer to the same target. Completion requires the task’s own condition. Wrong answers, unrelated actions and help tools do not complete tasks. Resuming must restore the saved task. Text remains readable and controls stay within the screen’s safe area.

> Experience outcome: understand German instructions, choose the right action and reuse the vocabulary in new household situations.

### 16. Privacy policy

Tap or click Privacy policy in the main menu to open the page on sinahm.de in your browser. Reading requires an internet connection and an available hosted page. Opening the link does not change progress or answer a task.

#### Open and read

During play, tap Menu then Pause, or press Escape on a keyboard. Scroll down in the main menu and choose Privacy policy. The page opens in your browser; return to the app to continue playing.

#### What the policy explains

The text explains on-device progress and preferences, online version checks, technical data from enabled Unity Diagnostics, retention and how to contact the developer about privacy. Lesson narration is prerecorded; reading the policy or listening to a lesson does not record your voice.

<!-- Technical tracking IDs remain defined in GDD-Technical-2026-11-30.md; preserved registry: GDD-01, GDD-02, GDD-03, GDD-04, GDD-05, GDD-06, GDD-07, GDD-08, GDD-09, GDD-10, GDD-11, GDD-12, GDD-13, GDD-14, GDD-15, GDD-16, GDD-17, GDD-18, GDD-19, GDD-20, GDD-21, GDD-22, GDD-23, GDD-24, GDD-25, GDD-26, GDD-27, GDD-28, GDD-29, GDD-30, GDD-31, GDD-32, GDD-33, GDD-34, GDD-35, GDD-36, GDD-37, GDD-38, GDD-39, GDD-40, GDD-41, GDD-42, GDD-43, GDD-44, GDD-45, GDD-46, GDD-47, GDD-48, GDD-49, GDD-50, GDD-51, GDD-52, GDD-53, GDD-54, GDD-55, GDD-56, GDD-57, GDD-58, GDD-59, GDD-60, GDD-61, GDD-62, GDD-63, GDD-64, GDD-65, GDD-66, GDD-67, GDD-68, GDD-69, GDD-70, GDD-71, GDD-72, GDD-73, GDD-74, GDD-75, GDD-76, GDD-77, GDD-78, GDD-79, GDD-80, GDD-81, GDD-82, GDD-83 -->

## Deutsch

### 1. Das Spiel auf einen Blick

DeutschRoom ist ein dreidimensionales Lernspiel aus der Ich-Perspektive. Es verbindet Deutsch mit Alltagshandlungen zu Hause: ein Wort hören, den Gegenstand im Raum finden und eine Anweisung handelnd beantworten.

| Merkmal | Beschreibung |
| --- | --- |
| Genre | Lernspiel mit Erkundung und Umgebungsinteraktion |
| Spielform | Einzelspieler; Ich-Perspektive; schrittweiser Lernpfad |
| Zielgruppe | Deutschlernende ab 7 Jahren mit visuellen, auditiven und handlungsorientierten Übungen |
| Schauplatz | Möblierte Wohnung mit Küche, Wohnzimmer, zwei Schlafzimmern, Flur und Bad |
| Steuerung | Touch auf Mobilgeräten; Tastatur und Maus am Computer |

#### Grundidee

Die Wohnung bildet einen begehbaren Wortschatzraum. Ein Löffel ist mehr als ein Wort auf einer Karte: Er liegt auf dem Tisch oder in einer Schublade, lässt sich aufheben und verleiht „Nimm den Löffel.“ Bedeutung. Wort, Ort und Handlung bilden den Kern des Spiels.

> Erlebnisziel: Eine deutsche Anweisung verstehen und das eigene Verständnis in der Umgebung sichtbar umsetzen.

### 2. Gestaltungsprinzipien

Die Übungen beginnen mit dem Erkennen von Gegenständen und führen zu Sprachentscheidungen, Anordnungen und Alltagssituationen. Vier Prinzipien verbinden diesen Lernweg.

#### 01 · Bedeutung im Kontext

Nomen erscheinen mit Artikel am jeweiligen Spielobjekt: der Löffel, die Gabel und das Messer.

#### 02 · Verstehen durch Handeln

Aufheben, Ablegen, Öffnen und Zustandswechsel sind praktische Antworten auf Anweisungen. Wo verlangt, wird vor der Sprachauswahl gehandelt.

#### 03 · Rückmeldung mit Korrekturmöglichkeit

Nach der richtigen Handlung steigt die Aufgabennummer und die nächste Anweisung erscheint. Fehler werden verständlich erklärt und können korrigiert werden; eine falsche Antwort löscht keinen Fortschritt.

#### 04 · Hilfe nach Bedarf

Wiederholung, Objektbenennung, Übersetzung und Karte unterstützen das Üben. In Wiederholungsaufgaben wird die Zielhilfe auf Wunsch eingeblendet.

#### Motivation zum Weiterspielen

Aufgabennummern, klare Rückmeldungen und wachsende Verantwortung machen den Fortschritt sichtbar: zunächst ein Gegenstand, dann zusammenhängende Handlungen und schließlich Entscheidungen anhand situativer Informationen. Nach dem Lernpfad bleibt die Wohnung zum freien Wiederholen zugänglich.

### 3. Der Weg der Spielenden

Mit Internet prüft der Start die Version, danach wird die Wohnung vorbereitet und das Menü geöffnet. Ein Pflicht-Update sperrt das Spiel: „Update öffnen“ antippen oder anklicken, installieren und „Erneut prüfen“ wählen. Ein optionales Update mit „Update öffnen“ installieren oder mit „Später“ überspringen. Ohne Internet oder bei ungültiger Antwort erscheint keine Meldung und das Spiel startet normal.

1. **Sprache wählen** — Persisch, Englisch, Arabisch oder Ukrainisch für Hilfe und Übersetzung
2. **Erste Schritte** — Sieben Schritte: umschauen, gehen, Löffel finden und hören, aufheben, drehen und zurücklegen
3. **Lernpfad beginnen** — Anweisung lesen oder hören und die erste Löffelaufgabe erledigen
4. **Üben und erweitern** — Objekte erkennen, wiederholen, Grammatik und kombinierte Situationen
5. **Fortsetzen oder frei üben** — Gespeicherten Stand fortsetzen; nach Abschluss frei üben

#### Der Ablauf jeder Aufgabe

> Anweisung → beobachten und suchen → handeln → bei Bedarf antworten → Rückmeldung → nächste Aufgabe

Die aktuelle Anweisung lässt sich wiederholen. Entspricht eine Handlung nicht dem Lernziel, bleibt die Aufgabe aktiv. Einführung, Übersetzung und Hilfen allein schließen keine Aufgabe ab.

### 4. Die Wohnung als Lernraum

Die Räume sind über einen gemeinsamen Flur verbunden. Jeder Bereich führt Wortschatz und Alltagshandlungen ein; zum Verstehen einer Anweisung müssen Sprache und Umgebung beachtet werden.

![Küche · Geschirr, Lebensmittel, Schränke und Geräte](VisualReview/kitchen-after.png)

![Wohnzimmer · Sitzmöbel, Beleuchtung und Wohngegenstände](VisualReview/living-room-after.png)

![Schlafzimmer · Schlafen, Aufbewahren und Lernen](VisualReview/bedroom-1-after.png)

![Bad · Hygiene, Wäsche und Reinigung](VisualReview/bathroom-after.png)

Die Wohnung enthält 53 tragbare Gegenstände (Geschirr, Werkzeuge, Lebensmittel) und 79 feste Ziele (Möbel, Ausstattung). Beschriftete Teile haben eigene Namen. Nahe am Fenster sichtbare Gartengegenstände durch Glas doppelt antippen/anklicken oder mit ANHÖREN / F benennen; sie lassen sich nicht aufheben und fügen keine Aufgaben hinzu.

Die Wanduhr im Flur zeigt automatisch die Ortszeit deines Geräts; Einstellen oder Antippen ist nicht nötig. Auch nach der Rückkehr ins Spiel bleibt sie synchron. Das Ablesen erfüllt keine Aufgabe.

### 5. Mechaniken & Steuerung

Die Markierung in der Bildschirmmitte dient dem Zielen. Die Interaktionstaste bietet je nach anvisiertem Objekt Aufheben oder Benutzen an. Es kann jeweils ein Objekt getragen werden; Griff und Handbewegung erfolgen automatisch.

| Aktion | Mobilgerät | Computer |
| --- | --- | --- |
| Bewegen und schauen | Linker Joystick; rechts ziehen | WASD; Maus bewegen |
| Aufheben / benutzen | AUFHEBEN / BENUTZEN | E |
| Objektname hören | Objekt doppelt antippen oder ANHÖREN | Objekt doppelt anklicken oder F |
| Teil benennen | DETAIL | Shift + F |
| Ablegen / drehen | ABLEGEN / DREHEN | G / R |
| Sitzen / hinlegen | Abwärts wischen und kurz halten; loslassen und für nächste Haltung wiederholen | C |
| Aufstehen | Aufwärts wischen und halten; oder AUFSTEHEN über dem Joystick | X erhöht um eine Haltung |
| Karte / Pause | Karte antippen / Menü | Karte anklicken / Esc |

#### Interaktionsregeln

Zum Interagieren nahe am Objekt stehen und es anvisieren. Türen und Schubladen öffnen und schließen sich. Auf erreichbaren, nach oben gerichteten Flächen ablegen; bei hohen Regalbrettern die Kante anvisieren. Drehung in 45-Grad-Schritten. Liegen erfolgt auf dem Bauch mit Blick nach vorne; Aufstehen braucht Kopffreiheit. Griffbenennung erhält die Türaktion.

Becken- und Duscharmaturen mit BENUTZEN oder E bedienen. Beckenwasser steigt mit Fließgeräusch; Schließen stoppt den Ton und leert das Becken. Duschtropfen sammeln sich in der Wanne und laufen nach dem Schließen ab. Pause hält Ton und Wasserbewegung an. Mit derselben Taste spülen und das Ende abwarten; der Deckel öffnet separat. Fortschritt erfordert die Lernhandlung. Zimmer- und Mikrowellentüren erzeugen beim Öffnen Geräusche.

### 6. Aufbau des Lernpfads

Der Lernpfad führt vom Kennenlernen der Gegenstände zum Satzverständnis, zu räumlichen Beziehungen und mehrschrittigen Situationen. Die Bezeichnungen A1.1 bis C1.2 dienen der internen Gliederung.

| Inhaltsbereich | Aufgabennummern | Anzahl | Übungsschwerpunkt |
| --- | --- | --- | --- |
| A1.1 | 1–60 | 60 | Tragbare Objekte und erste Ausstattung |
| A1.2 | 61–139 | 79 | Feste Ziele und erste Wiederholung |
| A2.1 | 140–198 | 59 | Wortabruf über Funktionshinweise |
| A2.2 | 199–238 | 40 | Artikel, Akkusativ und Verneinung |
| B1.1 | 239–278 | 40 | Plural, Raumbezüge und Besitz |
| B1.2 | 279–318 | 40 | Relativformen und kombinierte Handlungen |
| B2.1 | 319–338 | 20 | Handlungsfolge und situative Bedingungen |
| B2.2 | 339–358 | 20 | Präzise Entscheidungen und Ressourcen |
| C1.1 | 359–378 | 20 | Fälle E und M lesen und auswerten |
| C1.2 | 379–428 | 50 | Vereinbarungen, Aktualisierung und Übergabe |

#### Reihenfolge

Zunächst werden 53 tragbare Objekte und anschließend 79 feste Ziele eingeführt. Danach werden dieselben Wörter und Gegenstände in Wiederholung, Grammatik und neuen Situationen aufgegriffen. Die erste Aufgabe ist das Aufheben des Löffels; der Abschluss ist eine integrierte Wohnungsübergabe.

> Die Tabelle verwendet die für Spielende sichtbaren Aufgabennummern.

### 7. Vier Übungsformate

Jede Aufgabe verfolgt ein klares Ziel. Kombinierte Übungen prüfen sowohl die Handlung als auch die richtige Antwort; das Objekt nur zu sehen oder ohne Handlung zu antworten reicht nicht aus.

#### 106 · Aufheben

Den verlangten Gegenstand finden und tatsächlich aufheben. Dieses Format verbindet Anweisungsverständnis und Objekterkennung mit einer Handlung.

#### 92 · Benennen

Das konkrete Ziel finden und seinen Namen durch Benennung hören oder sehen. Feste Gegenstände müssen nicht aufgehoben werden.

#### 90 · Grammatik

Nach der geforderten Handlung die passende Sprachform auswählen, etwa Artikel, Plural oder räumlichen Bezug.

#### 140 · Kombinierte Situation

Zusammenhängende Handlungen oder Zustände umsetzen und die passende Antwort auswählen, etwa beim Tischdecken oder bei der Wohnungsübergabe.

#### Antwortprüfung & Rückmeldung

Die Handlung muss zum tatsächlichen Aufgabenziel passen. Szenarien können eine Reihenfolge, abgeschlossene Bewegungen, Endzustände oder das Unterlassen einer Handlung verlangen. Falsche Antworten und unpassende Interaktionen führen nicht weiter. Die neue Aufgabennummer und nächste Anweisung zeigen den Abschluss; Fehlerfeedback ermöglicht Korrektur ohne Lösungshinweis.

### 8. Ein vollständiges Übungsbeispiel

**der Löffel — Löffel**

1. **Anweisung** — Nimm den Löffel.
2. **Suche** — Die Spielfigur nähert sich dem Tisch und unterscheidet den Löffel von anderen Gegenständen.
3. **Interaktion** — Mit AUFHEBEN oder E wird der Löffel in die Hand genommen.
4. **Rückmeldung** — Die Aufgabennummer steigt; die nächste Anweisung erscheint und kann angehört werden.

#### Spätere Wiederaufnahme

Später ist der Löffel mehr als ein auswendig gelerntes Nomen. Er wird anhand seiner Funktion gefunden, erscheint als „den Löffel“ im Satz und wird neben einer Gabel in einer markierten Zone abgelegt. Unterschiedliche Handlungen verbinden Wort, Artikel und Satzbau.

> Zielwort: der Löffel  ·  Satzform: den Löffel  ·  Handlung: aufheben

### 9. Grammatik in der Umgebung

Grammatikübungen greifen vertraute Gegenstände auf. Zuerst wird die passende Handlung ausgeführt, danach die richtige Form gewählt. So bleibt die Sprachfrage mit der Situation verbunden.

| Thema | Beispiel aus dem Spiel |
| --- | --- |
| Artikel in der Grundform | … Löffel → der |
| Bestimmter Artikel im Akkusativ | Ich nehme … Messer. → das |
| Unbestimmter Artikel | Ich brauche … Glas. → ein |
| Verneinung | Ich brauche … Apfel. → keinen |
| Plural | das Ei → die Eier |
| Richtung und Ort | neben die Gabel / neben der Gabel |
| Besitz | Ich nehme … Messer. → ihr |
| Relativpronomen | Das ist das Glas, … auf der Karte zu sehen ist. → das |

#### Logik räumlicher Übungen

Eine markierte Tischzone verdeutlicht den Handlungsort. Beim Ablegen des Löffels neben einer Gabel wird die tatsächliche Position geprüft; die Sprachfrage unterscheidet anschließend Bewegungsrichtung und Ort. „Wohin?“ und „Wo?“ werden räumlich und sprachlich erfahrbar.

### 10. Situationen & Lesefälle

Kombinierte Aufgaben führen von einer einzelnen Anweisung zu mehreren Bedingungen: Tisch vorbereiten, Gegenstand richtig ablegen, Gerätezustand ändern oder vor einer Entscheidung aktuelle Informationen erfragen.

#### E · Komfort & Ressourcen

Notwendige Nutzung von unnötigem Betrieb unterscheiden; anhand vorhandener Angaben über Leselicht, Wasser und Haube entscheiden.

#### M · Beobachtung & Beschwerde

Beobachtung, persönliche Deutung und nachgewiesene Ursache trennen; einen klaren Bericht über Türen, Wasser und Ausstattung wählen.

#### W · WG-Vereinbarung

Unterschiedliche Bedürfnisse berücksichtigen, Ausnahmen klären und nach Ende des Bedarfs den vereinbarten Zustand wiederherstellen.

#### H · Wohnungsübergabe

Mehrere Nachrichten zusammenführen, aktuelle Angaben erkennen und den Endzustand gemäß letzter Bestätigung herstellen.

Die vier Fälle umfassen insgesamt 16 deutsche Seiten und können gelesen und angehört werden. Zugehörige Aufgaben verbinden Lesebestätigung, Auswahl einer Rückfrage, Handlung und passende Antwort. Jede Situation beginnt mit einer festgelegten Anordnung und einem klaren Ziel.

### 11. Oberfläche & Spielerführung

*Schematische Oberfläche mit Funktion und Position der Elemente*

Die kleine Aufgabenkarte rechts oben zeigt die Nummer und ermöglicht die Wiederholung der Anweisung. Deutsch und gewählte Übersetzung erscheinen gemeinsam in einer vorübergehenden Meldung. Lange Texte lassen sich scrollen; Fingerhalten oder Alt mit Zeiger erhält die Lesezeit.

| Werkzeug | Wann es erscheint |
| --- | --- |
| Bewegen, Schauen und Menü | Von Beginn an |
| Namen anhören | Nach einer Erledigung, bei benennbarem Ziel |
| Karte | Nach drei Erledigungen |
| Details | Nach fünf Erledigungen, bei benanntem Teil |
| Ablegen und Drehen | Beim Tragen und verfügbarer Aktion |

Minikarte für Position, Blickrichtung, goldenen Weg und Entfernung vergrößern. In Wiederholungen zeigt „Ziel zeigen“ oder H die Hilfe. Menu öffnet Pause und Musiksteuerung; Antippen oder Anklicken außerhalb dieser Optionen schließt nur das Schnellmenü. Pause führt zu Einführung, Einstellungen und Fortsetzen. Die Näherkommen-Meldung durch Antippen außerhalb schließen.

### 12. Das Ziel finden

Wenn ein Gegenstand schwer zu finden ist, markiert die Kartenhilfe das verlangte Exemplar blau, auch hinter einer Schranktür oder Wand. Weg und Aufgabenhandlung werden weiterhin selbst ausgeführt.

1. **Karte öffnen** — Karte antippen; am Computer Alt halten und anklicken.
2. **Hilfe wählen** — Help wählen. Die Karte schließt sich und das Ziel wird blau markiert.
3. **Blauer Markierung folgen** — Raum, Entfernung und Richtung beachten. Eine versperrende geschlossene Tür wird ebenfalls blau markiert und die Hilfe erklärt das Öffnen.
4. **Anweisung ausführen** — Zum Ziel gehen und die geforderte Handlung ausführen. Zum Abschalten die Karte öffnen und Hide help wählen.

> Wiederholungsziele werden nur auf Wunsch sichtbar. Die blaue Hilfe endet bei der nächsten Aufgabe; sie verrät keine Antworten und führt keine Handlungen automatisch aus.

Bei Ablageaufgaben zeigt eine blaue Markierung den nächsten Zielort. Lese- oder Antwortschritte ohne räumliches Ziel verweisen auf die jeweilige Anweisung.

### 13. Ton, Sprache & Lesbarkeit

Die Unterrichtssprache ist Deutsch. Die Hilfssprache unterstützt das Verständnis von Anweisungen und Steuerung; sie bleibt von Antwort und Handlung getrennt.

#### DE · Deutsche Sprachausgabe

Namen mit Artikel, Anweisungen und Lernrückmeldungen werden deutsch gesprochen. Audiodateien sind enthalten und werden ohne Internetverbindung abgespielt.

#### 4 · Vier Hilfssprachen

Persisch, Englisch, Arabisch und Ukrainisch stehen für Einführung und Anweisungsübersetzung zur Wahl. Sprache und Übersetzungsanzeige sind einstellbar.

#### Aa · Text und Lesezeit

Nur Text, nur Stimme oder beides sind wählbar. Lange Texte lassen sich scrollen; Persisch und Arabisch werden rechts nach links gesetzt.

#### ♪ · Tonsteuerung

Sprechlautstärke, Tontest und „Ich höre nichts“ sind verfügbar. Musik wird im Menü über eine lesbare Ein-/Aus-Anzeige getrennt gesteuert und während des Sprechens abgesenkt.

Die zweisprachige Anzeige ist anfangs aktiv. Nach jeweils 50 erledigten Aufgaben bis 400 fragt das Spiel erneut nach der Übersetzung; die Einstellung bleibt jederzeit änderbar. Hilfsübersetzungen verraten keine richtige Antwort und erzeugen allein keinen Fortschritt.

Jeder Schritt beim Gehen oder Laufen erzeugt einen kurzen Ton; im Stillstand, bei Blockierung, Pause, Sitzen oder Liegen bleibt er aus. Zimmertüren, Kühlschrank, Schränke und Schubladen haben Öffnungs-/Schließgeräusche; Mikrowellen- und Waschmaschinentür teilen ihre Töne. Lichtschalter klicken bei manueller Bedienung, Dunstabzugshaube und Dusche sind nur eingeschaltet hörbar. Diese Effekte pausieren mit dem Spiel und erfüllen keine Aufgaben.

### 14. Bildsprache & Präsenz

![Küchenwerkzeuge und Oberflächen; tatsächliche Ansicht aus dem Spiel](VisualReview/kitchen-final-tools-after.png)

#### Umgebung & Materialien

Holz, Stoff, Metall, Fliesen, warmes Licht und dezente Farben unterscheiden die Räume. Werkzeuge bleiben aus üblicher Spielentfernung erkennbar; Details unterstützen Erkennung und Orientierung. Das Haus-/DE-Symbol ist für Spieleausgaben und Browser-Tabs gemeinsam. Vier Fotos schmücken Wohnzimmer, Schlafzimmer und Flur; die Bilder von Schazdeh-Garten und Ferdowsi sind benennbar, ohne Aufgaben hinzuzufügen.

#### Figur & Bewegung

Die Ich-Perspektive versetzt Spielende unmittelbar in die Handlung. Beim Tragen ist die Hand sichtbar; Beinbewegungen folgen der Bewegungsrichtung. Sitzen und Liegen verändern den Blickwinkel. Im Badezimmerspiegel ist die vollständige Figur sichtbar.

> Oberflächenpalette: Dunkelblau für Leseflächen, Mint für Hervorhebungen und Gold für Kartenwege.

### 15. Fortschritt, Daten & technischer Aufbau

#### Speichern & Fortsetzen

Aufgabenfortschritt und gespeicherte Positionen tragbarer Objekte werden auf dem jeweiligen Gerät gespeichert. Fortsetzen erfolgt über das Menü; ein Neustart erfordert Bestätigung. Sprach-, Ton- und Anzeigeeinstellungen sind vom Lernfortschritt getrennt. Tür- und Armaturzustände gehören nicht zur dauerhaften Anordnung; Szenarien setzen ihre eigenen Anfangsbedingungen.

#### Inhaltsarchitektur

| Ebene | Aufgabe |
| --- | --- |
| Engine und Rendering | Unity 6 mit URP; eine leichte Startszene lädt die 3D-Wohnung asynchron |
| Steuerung und Interaktion | Bewegung, Blick, Haltung, Benennung, Aufheben und Ablage |
| Fortschrittslogik | Aufgabenbedingungen prüfen, nächste Aufgabe aktivieren und Fortschritt erhalten |
| Lerndaten | Anweisungen, Antworten, Ziele und Szenarien in JSON-Katalogen |
| Sprache und Ton | Enthaltene Übersetzungen und deutsche Sprachdateien |

#### Abnahmekriterien für das Spielerlebnis

Anweisung, Objektname, Sprachausgabe und Handlung müssen dasselbe Ziel betreffen. Abschluss setzt die jeweilige Aufgabenbedingung voraus. Falsche Antworten, unpassende Handlungen und Hilfen schließen nichts ab. Fortsetzen stellt die gespeicherte Aufgabe wieder her. Texte bleiben lesbar, Bedienelemente im sicheren Bildschirmbereich.

> Erlebnisresultat: Deutsche Anweisungen verstehen, passende Handlungen wählen und denselben Wortschatz auf neue Alltagssituationen übertragen.

### 16. Datenschutzerklärung

Im Hauptmenü Privacy policy antippen oder anklicken, um die Seite auf sinahm.de im Browser zu öffnen. Zum Lesen sind Internet und eine erreichbare Webseite erforderlich. Das Öffnen verändert weder den Fortschritt noch die Antwort auf eine Aufgabe.

#### Öffnen und lesen

Im Spiel Menu und dann Pause antippen oder Escape auf der Tastatur drücken. Im Hauptmenü nach unten scrollen und Privacy policy wählen. Die Seite öffnet sich im Browser; zum Weiterspielen zur App zurückkehren.

#### Was die Erklärung beschreibt

Der Text erläutert lokalen Fortschritt und Einstellungen, Online-Versionsprüfungen, technische Daten der aktivierten Unity Diagnostics, Aufbewahrung und Kontaktmöglichkeiten zum Datenschutz. Die Lernstimme ist vorab aufgenommen; das Lesen oder Anhören einer Lektion zeichnet Ihre Stimme nicht auf.

<!-- Technical tracking IDs remain defined in GDD-Technical-2026-11-30.md; preserved registry: GDD-01, GDD-02, GDD-03, GDD-04, GDD-05, GDD-06, GDD-07, GDD-08, GDD-09, GDD-10, GDD-11, GDD-12, GDD-13, GDD-14, GDD-15, GDD-16, GDD-17, GDD-18, GDD-19, GDD-20, GDD-21, GDD-22, GDD-23, GDD-24, GDD-25, GDD-26, GDD-27, GDD-28, GDD-29, GDD-30, GDD-31, GDD-32, GDD-33, GDD-34, GDD-35, GDD-36, GDD-37, GDD-38, GDD-39, GDD-40, GDD-41, GDD-42, GDD-43, GDD-44, GDD-45, GDD-46, GDD-47, GDD-48, GDD-49, GDD-50, GDD-51, GDD-52, GDD-53, GDD-54, GDD-55, GDD-56, GDD-57, GDD-58, GDD-59, GDD-60, GDD-61, GDD-62, GDD-63, GDD-64, GDD-65, GDD-66, GDD-67, GDD-68, GDD-69, GDD-70, GDD-71, GDD-72, GDD-73, GDD-74, GDD-75, GDD-76, GDD-77, GDD-78, GDD-79, GDD-80, GDD-81, GDD-82, GDD-83 -->

<!-- Maintenance source: Presentation/content.json; renderer: ../Tools/Documentation/generate_gdd.py. -->

[Game stages](GameStages.md)
