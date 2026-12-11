# PetCare – Phase 4 Part 1 (ASP.NET Core MVC / Razor)

## تشغيل المشروع (من غير أي سيرفر أو داتابيز)
1. نزّل **.NET 8 SDK**: https://dotnet.microsoft.com/download/dotnet/8.0  (اتأكد: `dotnet --version`)
2. افتح terminal جوه فولدر `PetCare.Web` ونفّذ:
   ```
   dotnet run
   ```
3. افتح http://localhost:5080  (أو Visual Studio: افتح `PetCare.sln` واضغط F5)

أول مرة محتاج إنترنت بس عشان NuGet restore (Bootstrap متحمل جوه المشروع، فمفيش CDN).

## Demo login
صفحة Login فيها أزرار Quick login لكل role (أي password شغال):
owner@petcare.com • vet@petcare.com • reception@petcare.com • inventory@petcare.com • admin@petcare.com

## الداتابيز (SQL Server) – للتسليم
شغّل بالترتيب في SSMS: `Database/01_CreateSchema.sql` ← `02_SeedData.sql` ← `03_Queries.sql` (للمراجعة).
الـ GUI في Part 1 بتقرأ من `Data/SampleData.cs` (بيانات تجريبية)، وفي Part 2 هنبدلها بـ queries حقيقية.
