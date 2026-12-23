# بیلد خودکار اندروید DeutschRoom

فایل `.github/workflows/android-build.yml` پس از push به `main` یا اجرای دستی از
تب Actions، با Unity **6000.6.7f1** یک APK آزمایشی می‌سازد. اجرای بیلد روی سرور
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
   بروید. Android test APK را انتخاب و Run workflow را بزنید، یا یک commit جدید
   روی `main` push کنید.

[راهنمای فعال‌سازی GameCI](https://game.ci/docs/github/activation/)

## دریافت خروجی

پس از موفقیت اجرا، در همان صفحهٔ اجرا بخش Artifacts را باز کنید و
`DeutschRoom-test-APK-…` را دانلود و ZIP را باز کنید. بیلد اول ممکن است به‌دلیل
دریافت Unity و واردکردن منابع طول بکشد. خروجی‌ها هفت روز نگهداری می‌شوند.
اگر اجرای بیلد شکست خورد، گزارش مراحل و فایل گزارش موجود را بررسی کنید؛ خطای
لایسنس با تغییر کد بازی حل نمی‌شود. Unity Personal به معنی رایگان‌بودن نامحدود
زمان و فضای GitHub Actions نیست؛ سهمیهٔ حساب GitHub نیز اعمال می‌شود.

## محدودهٔ فعلی و Google Play

- خروجی فعلی APK آزمایشی با شناسهٔ `com.Sinahm.DeutschRoom` و نسخه/کد نسخهٔ `1` است.
- تنظیمات Startup سپس SampleScene و پردازش آیکن و خاموش‌بودن splash اصلی حفظ می‌شوند.
- APK با امضای debug محیط بیلد ساخته می‌شود؛ امضا بین ماشین‌های تازه ممکن است فرق کند.
  این مسیر برای انتشار یا تضمین نصب به‌عنوان به‌روزرسانی روی APK قبلی نیست.
- هیچ نصب روی گوشی یا آپلود Google Play انجام نمی‌شود.
- برای مرحلهٔ انتشار باید AAB با upload key ثابت ساخته شود، دسترسی Google Play
  متصل شود و شمارهٔ نسخهٔ نصب‌شده و بررسی API همراه با افزایش versionCode هماهنگ شوند.
  اکنون StartupBuildValidation کد نسخه را عمداً روی `1` می‌گذارد؛ افزودن run number
  به نام فایل به‌تنهایی نسخهٔ اپ را افزایش نمی‌دهد.
