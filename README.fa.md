# شیءگرایی در سی‌شارپ

[English](README.md) · [Tests](Tests.cs)

<div dir="rtl">

اگر سه کلاینت از یک API برای بازپرداخت استفاده کنند، کدام بخش باید اعتبار مبلغ را بررسی کند؟ از شیئی شروع کنید که مانده را نگه می‌دارد و بعد ببینید چطور می‌توان پیاده‌سازی را بدون تغییر فراخواننده عوض کرد.

هر فایل نمونه یک برنامهٔ مستقل است. برای اجرای آن به کیت توسعهٔ دات‌نت ۱۰ نیاز دارید. دستور دوم همهٔ تست‌های مخزن را اجرا می‌کند و بار اول بسته‌های تست را از NuGet می‌گیرد.

</div>

```sh
dotnet run -p:PublishAot=false --file Encapsulation.cs
dotnet test Examples.Tests.csproj
```

<div dir="rtl">

### تفاوت مفاهیم

- **کپسوله‌سازی و انتزاع** — شیء پرداخت از تغییر نامعتبر مانده جلوگیری می‌کند. انتزاع ساعت، نیاز به دانستن منبع زمان را از بین می‌برد. اولی روی تغییر وضعیت و دومی روی دانسته‌های فراخواننده تمرکز دارد.
- **ارث‌بری و چندریختی** — رویدادهای گزارش یک پیاده‌سازی مشترک برای قالب‌بندی دارند. هزینه‌های صورت‌حساب تنها یک قرارداد مشترک دارند. وقتی همهٔ زیرنوع‌ها از قواعد پایه پیروی می‌کنند، ارث‌بری انتخاب مناسبی است.

</div>

## مثال‌ها

[Encapsulation](#encapsulation) · [Abstraction](#abstraction) · [Inheritance](#inheritance) · [Polymorphism](#polymorphism)

### Encapsulation

<div dir="rtl">

**کپسوله‌سازی** — بازپرداخت نباید از مانده بیشتر شود. تنها متد Refund می‌تواند مقدار Remaining را تغییر دهد. یک بازپرداخت دوم با مبلغ بیش از مانده بفرستید و بررسی کنید که تراکنش ناموفق مانده را تغییر نمی‌دهد.

</div>

[Encapsulation.cs](Encapsulation.cs) · `dotnet run -p:PublishAot=false --file Encapsulation.cs` → `Remaining: 65`

### Abstraction

<div dir="rtl">

**انتزاع** — برای تشخیص انقضای نشست تنها زمان فعلی لازم است. TimeProvider جزئیات خواندن ساعت را پنهان می‌کند. ساعت تست را دقیقاً روی لحظهٔ انقضا قرار دهید تا بدون انتظار، مرز اعتبار نشست را بررسی کنید.

</div>

[Abstraction.cs](Abstraction.cs) · `dotnet run -p:PublishAot=false --file Abstraction.cs` → `Active: False`

### Inheritance

<div dir="rtl">

**ارث‌بری** — هم ورود کاربر و هم بازپرداخت باید با نام انجام‌دهنده ثبت شوند. کلاس پایه قالب گزارش را تعیین می‌کند و هر زیرکلاس فقط شرح رویداد را می‌سازد. یک رویداد تغییر نقش اضافه کنید و پیشوند گزارش را ثابت نگه دارید.

</div>

[Inheritance.cs](Inheritance.cs) · `dotnet run -p:PublishAot=false --file Inheritance.cs` → `sara | refunded P42`

### Polymorphism

<div dir="rtl">

**چندریختی** — صورت‌حساب می‌تواند هم اشتراک ثابت و هم هزینهٔ مصرف داشته باشد. هر نوع هزینه مبلغ خود را حساب می‌کند. یک دورهٔ آزمایشی رایگان اضافه کنید و حلقهٔ جمع مبالغ را دست‌نخورده بگذارید.

</div>

[Polymorphism.cs](Polymorphism.cs) · `dotnet run -p:PublishAot=false --file Polymorphism.cs` → `Total: 38`

---

[اصول SOLID در سی‌شارپ](https://github.com/H-Amini/csharp-solid) · [الگوهای طراحی در سی‌شارپ](https://github.com/H-Amini/csharp-design-patterns)
