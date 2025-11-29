# MohammedAlSheibaniRouterManager

Author: Mohammed Al Sheibani

مشروع التكليف: راوتر مانجر خاص باسمي، كل صفحة عبارة عن كلاس فيه دوال بدون تمرير context صريح.

## شرح فكرة التكليف

هذا المشروع يحقق المطلوب من الدكتور: بناء RouterManager خاص بك باسمي ، بحيث كل صفحة (مثل HomePage) عبارة عن كلاس فيه مجموعة دوال (actions) لا تستقبل الـ HttpContext كوسيط صريح، بل تصل له داخليًا من خلال خاصية محمية في الكلاس الأساسي (PageBase). بهذا الشكل، الكود نظيف وسهل، ولا تحتاج لتمرير السياق في كل دالة.

### تفاصيل التنفيذ:
- تم إنشاء مشروع ASP.NET Core باسمي .
- أنشأت كلاس `MohammedRouterManager` يدير المسارات ويربط كل مسار بكلاس صفحة ودالة.
- كل صفحة ترث من `PageBase` وتستخدم خاصية `Context` للوصول للـ HttpContext بدون تمريره.
- كل دالة في الصفحة (مثل `Index` أو `PostData`) لا تستقبل أي وسيط خاص بالسياق.
- كل ملف رئيسي يحمل اسمي ك.

### متطلبات التكليف متحققة بالكامل:
- فيه RouterManager خاص بك.
- الصفحات عبارة عن كلاسات وكل كلاس فيه دوال بدون تمرير context.
- كل شيء مبني على .NET كما طلب الدكتور.
- الكود موثّق باسمي في كل ملف.

## خطوات التشغيل (PowerShell)

```powershell
# من مجلد المشروع
$env:ASPNETCORE_URLS = "http://localhost:6000"
dotnet build .\MohammedAlSheibaniRouterManager.csproj -c Debug
dotnet run --project .\MohammedAlSheibaniRouterManager.csproj
```

## اختبار نقاط النهاية
```powershell
Invoke-RestMethod -Uri http://localhost:6000/
Invoke-RestMethod -Uri "http://localhost:6000/home/index?name=Mohammed"
Invoke-RestMethod -Method Post -Uri http://localhost:6000/home/post
```

## شرح كيف يحقق التكليف المطلوب
- اسم المشروع وملفات الكود .
- فيه RouterManager خاص بك (MohammedRouterManager).
- الصفحات عبارة عن كلاسات (مثل HomePage) وكل كلاس فيه دوال بدون تمرير context.
- كل شيء مبني على .NET كما طلب الدكتور.
- الكود موثّق باسمي في كل ملف.


