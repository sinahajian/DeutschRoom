# انتشار سیاست حریم خصوصی DeutschRoom

صفحهٔ آمادهٔ میزبانی: `deutschroom-privacy.html`؛ اپ پیوند همین صفحه را در مرورگر باز می‌کند.
منبع مشترک `policy.json` است. پس از ویرایش منبع، این دو دستور را اجرا کنید:

```sh
python3 Tools/Documentation/generate_privacy.py
python3 Tools/Documentation/generate_privacy.py --check
```

## مبنای متن

- نام، نشانی و ایمیل: https://sinahm.de/en/impressum
- میزبانی Contabo و سیاست نگهداری ۱۴روزهٔ لاگ‌ها: https://sinahm.de/en/datenschutz
- ذخیرهٔ پیشرفت، چیدمان و تنظیمات: کد PlayerPrefs و LearningProgress همین پروژه.
- بررسی نسخه: StartupLoadingScreen و AppUpdatePolicy؛ شناسهٔ اپ در درخواست ارسال
  می‌شود، اما کد نسخه و پیشرفت بازی در این درخواست فرستاده نمی‌شوند.
- Diagnostics طبق درخواست مالک فعال می‌ماند. `m_EngineDiagnosticsEnabled: 1` و
  cloudProjectId در تنظیمات پروژه موجودند. تبلیغات، Analytics SDK و خرید درون‌برنامه‌ای
  فعال نیستند؛ غیرفعال‌بودن Analytics به معنی غیرفعال‌بودن Diagnostics نیست.
- Unity برای Diagnostics مدت پیش‌فرض ۹۰ روز را اعلام کرده است. تنظیمات واقعی Dashboard
  و هر تغییر در نگهداری یا استفادهٔ داده باید با متن سیاست هماهنگ شود.

## میزبانی

1. فایل HTML را روی `https://sinahm.de/deutschroom-privacy.html` منتشر کنید؛
   دکمهٔ اپ به همین URL وصل است. میزبانی صفحه هنوز انجام نشده است. اگر URL تغییر کرد،
   PrivacyPolicyUrl در RoomExperience.cs و متن سیاست را نیز به‌روز کنید.
2. آدرس نهایی باید HTTPS عمومی با گواهی معتبر باشد و بدون ورود به حساب، محدودیت
   جغرافیایی یا نیاز به JavaScript متن را نشان دهد. فایل را به صورت صفحهٔ وب ارائه کنید،
   نه دانلود یا PDF. در سایت تک‌صفحه‌ای، مسیر نباید به صفحهٔ اصلی redirect شود.
3. همان آدرس واقعی و آزموده‌شده را در Play Console → App content → Privacy policy
   ثبت کنید. تا قبل از آپلود و بررسی صفحه، آدرس پیشنهادی را به‌عنوان لینک فعال ثبت نکنید.
4. نسخهٔ جدید اپ باید ساخته شود تا دکمهٔ Privacy policy در منوی اصلی موجود باشد؛
   دکمه مرورگر دستگاه را باز می‌کند و خواندن صفحه به اینترنت نیاز دارد.

## مواردی که کد محلی اثبات نمی‌کند

سیاست ۱۴روزه بر اساس اعلام فعلی خود سایت نوشته شده؛ باید برای API بررسی آپدیت هم
اعمال شود. Dashboard Unity و ترافیک واقعی بستهٔ انتشار در این کار مشاهده نشده‌اند.
تنظیمات پردازش/انتقال Unity، قراردادهای پردازش، مبنای حقوقی و مخاطبان انتخاب‌شدهٔ
Play Console باید با رفتار واقعی انتشار هماهنگ باشند. متن سیاست به‌تنهایی جای سازوکار
رضایت لازم را نمی‌گیرد؛ مخصوصاً اگر انتشار برای کودکان باشد. فرم Data safety را نیز
بر اساس همهٔ ارسال‌های واقعی، از جمله Diagnostics، پر کنید؛ گزینهٔ «هیچ داده‌ای جمع
نمی‌شود» فقط به دلیل محلی‌بودن پیشرفت قابل نتیجه‌گیری نیست.

منابع:
- https://support.google.com/googleplay/android-developer/answer/9859455
- https://support.google.com/googleplay/android-developer/answer/10144311
- https://docs.unity.com/en-us/cloud/developer-data/privacy-overview
- https://docs.unity.com/en-us/cloud/developer-data-framework/data-collection-settings
- https://unity.com/legal/game-player-and-app-user-privacy-policy
