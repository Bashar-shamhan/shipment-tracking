# اختبار الدخان (Smoke Test)

برنامج كونسول صغير يختبر طبقة البيانات (BLL + DAL) ضد SQL Server حقيقي:
تسجيل الدخول (صحيح/خاطئ)، إضافة شحنة، تتبعها، البحث، تحديث الموقع،
ورفض البيانات غير الصالحة (مرسل فارغ، خط عرض خارج النطاق).

## التشغيل محلياً (Windows)

1. ابنِ الحل (`ShipmentTracking.sln`) في Visual Studio.
2. نفّذ `Database/Database.sql` في SSMS.
3. إن كان خادم SQL لديك غير LocalDB، عدّل `Data Source` في `SmokeTest.exe.config`.
4. من Developer Command Prompt في جذر المستودع:
   ```
   csc /nologo /target:exe /out:tests\SmokeTest.exe /r:System.dll /r:System.Data.dll /r:System.Configuration.dll /r:ShipmentTracking.PL\bin\Release\ShipmentTracking.BLL.dll /r:ShipmentTracking.PL\bin\Release\ShipmentTracking.DAL.dll tests\SmokeTest.cs
   tests\SmokeTest.exe
   ```
   النجاح = `ALL SMOKE TESTS PASSED` ورمز الخروج 0.

## التشغيل التلقائي

يعمل الاختبار نفسه في GitHub Actions (`.github/workflows/ci.yml`) عند كل دفع إلى `main`:
بناء الحل + تنفيذ سكربت قاعدة البيانات على LocalDB + تجميع الاختبار وتشغيله.
