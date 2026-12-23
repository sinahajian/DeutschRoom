# بیلد خودکار اندروید DeutschRoom

فایل `.github/workflows/android-build.yml` پس از push به `main` یا اجرای دستی از
تب Actions، با Unity **6000.6.7f1** یک AAB امضاشده برای Google Play می‌سازد. اجرای بیلد روی سرور
GitHub است؛ کامپیوتر شخصی لازم نیست روشن باشد. این گردش‌کار هنوز روی GitHub اجرا
نشده و تا ثبت لایسنس موفق نمی‌شود. فایل‌ها باید commit و push شوند تا GitHub آن‌ها
را ببیند.

## تنظیم اولیهٔ Unity Personal

1. Unity Hub را باز کنید و وارد حساب Unity شوید.
2. به Preferences → Licenses بروید؛ در صورت نیاز Add → Get a free personal license
   را بزنید. روش فعال‌سازی ممکن است با نسخهٔ Hub متفاوت باشد.
3. فایل لایسنس `.ulf` را پیدا کنید. مسیر معمول در مک:
   `/Library/Application Support/Unity/Unity_lic.ulf`.
   هنگام آماده‌سازی این پروژه فایل در این مسیر و مسیر مشابه زیر Library کاربر
   موجود نبود؛ اگر Hub فایل تولید نکرد، راهنمای رسمی GameCI را دنبال کنید.
4. [تنظیمات Secrets مخزن](https://github.com/sinahajian/DeutschRoom/settings/secrets/actions)
   را باز کنید و با New repository secret این سه مقدار را ثبت کنید:

   | نام | مقدار |
   | --- | --- |
   | `UNITY_LICENSE` | محتوای کامل فایل `.ulf`، نه نام یا مسیر آن |
   | `UNITY_EMAIL` | ایمیل حساب Unity |
   | `UNITY_PASSWORD` | رمز حساب Unity |

   این مقادیر را فقط در Secrets وارد کنید؛ در Git یا پیام گفتگو قرار ندهید.
5. طبق راهنمای GameCI، بعد از کپی فایل لایسنس از Unity Hub خارج شوید تا صندلی
   Personal روی مک درگیر نماند. قبل از استفادهٔ دوباره از Unity محلی، وضعیت لایسنس
   را بررسی کنید؛ اجرای محلی و CI ممکن است برای فعال‌سازی به هماهنگی نیاز داشته باشند.
6. پس از push تنظیمات، به [Actions مخزن](https://github.com/sinahajian/DeutschRoom/actions)
   بروید. Android build را انتخاب و Run workflow را بزنید، یا یک commit جدید
   روی `main` push کنید.

[راهنمای فعال‌سازی GameCI](https://game.ci/docs/github/activation/)

## دریافت خروجی

پس از موفقیت اجرا، در همان صفحهٔ اجرا بخش Artifacts را باز کنید و
`DeutschRoom-aab-…` را دانلود و ZIP را باز کنید؛ فایل `.aab` داخل آن برای آپلود در Play Console است. برای نصب مستقیم روی گوشی، هنگام Run workflow گزینهٔ `apk` را انتخاب کنید. بیلد اول ممکن است به‌دلیل
دریافت Unity و واردکردن منابع طول بکشد. خروجی‌ها هفت روز نگهداری می‌شوند.
اگر اجرای بیلد شکست خورد، گزارش مراحل و فایل گزارش موجود را بررسی کنید؛ خطای
لایسنس با تغییر کد بازی حل نمی‌شود. Unity Personal به معنی رایگان‌بودن نامحدود
زمان و فضای GitHub Actions نیست؛ سهمیهٔ حساب GitHub نیز اعمال می‌شود.

## امضای Google Play

چهار Secret زیر نیز برای خروجی پیش‌فرض AAB لازم‌اند:

| نام | مقدار |
| --- | --- |
| `ANDROID_KEYSTORE_BASE64` | محتوای فایل upload keystore به صورت Base64 |
| `ANDROID_KEYSTORE_PASS` | رمز فایل keystore |
| `ANDROID_KEYALIAS_NAME` | نام alias کلید |
| `ANDROID_KEYALIAS_PASS` | رمز همان کلید |

GameCI فایل کلید را در محیط موقت می‌سازد و روش پیش‌فرض بیلد آن تنظیمات امضا را
اعمال می‌کند. مسیر محلی فایل keystore روی مک لازم نیست در GitHub موجود باشد.
خود فایل کلید و محتوای آن و رمزها را در کد یا Git ثبت نکنید.

## نسخه‌ها و خروجی

- هر push به `main` یک AAB با شناسهٔ `com.Sinahm.DeutschRoom` می‌سازد.
- نسخهٔ نمایشی فعلاً `1` است؛ `versionCode` اندروید از شمارندهٔ اجرای همین workflow
  گرفته می‌شود و با هر اجرای جدید افزایش می‌یابد. اجرای دوبارهٔ همان run کد جدید
  نمی‌سازد؛ برای آپلود نسخهٔ بعدی یک run جدید لازم است.
- پیش از جایگزین‌کردن workflow یا انتقال مخزن، شمارنده را با بالاترین کد نسخهٔ
  آپلودشده هماهنگ کنید؛ Google Play کد تکراری یا پایین‌تر را برای به‌روزرسانی نمی‌پذیرد.
- بررسی API در دستگاه Android کد نسخهٔ نصب‌شده را از PackageManager می‌خواند؛
  minimumSupportedVersionCode و latestVersionCode سرور باید به همین کدها اشاره کنند،
  نه صرفاً نسخهٔ نمایشی `1`.
- Startup سپس SampleScene و پردازش آیکن و خاموش‌بودن splash اصلی حفظ می‌شوند.
- Run workflow با build_format برابر `apk` یک APK آزمایشی با امضای debug می‌سازد.
  امضای آن با AAB انتشار یکسان نیست و برای Google Play نیست.
- اعتبارسنجی workflow امضای AAB را بررسی می‌کند. پذیرش Google Play، ظاهر دستگاه
  و رفتار بستهٔ نهایی تنها پس از بیلد واقعی و آزمون مربوط تأیید می‌شوند.

## اولین آپلود و اتصال انتشار خودکار

خروجی AAB را ابتدا در Play Console، بخش Internal testing، برای اپ صحیح آپلود کنید
و Play App Signing و اطلاعات لازم انتشار را تکمیل کنید. از کلید upload نسخهٔ پشتیبان
نگه دارید. فایل خروجی فعلی CI به‌صورت خودکار در Google Play آپلود نمی‌شود.

مرحلهٔ بعد ایجاد Google Cloud Service Account، فعال‌کردن Google Play Developer API
و دادن دسترسی تست همان اپ در Play Console است. پس از اتصال این دسترسی، مرحلهٔ آپلود
به workflow افزوده می‌شود. در حال حاضر هیچ نصب روی گوشی یا انتشار عمومی انجام نمی‌شود.

[دسترسی API گوگل](https://developers.google.com/android-publisher/getting_started)
[امضای Android](https://developer.android.com/studio/publish/app-signing)
