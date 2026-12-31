using System;
using ShipmentTracking.BLL;

// Smoke test for the shipment-tracking data layer (BLL + DAL) against a real SQL Server.
// C# 5 compatible (compiled with the .NET Framework csc.exe in CI).
// Run after building the solution and executing Database/Database.sql.
// Exit code 0 = all checks passed.
class SmokeTest
{
    static int Main()
    {
        try
        {
            AuthService auth = new AuthService();
            Check(auth.Login("admin", "admin123") == "Admin", "login admin");
            Check(auth.Login("admin", "wrong") == null, "login wrong password rejected");
            Check(auth.Login("noone", "x") == null, "login unknown user rejected");

            ShipmentService svc = new ShipmentService();
            int id = svc.AddShipment("اختبار", "مستلم", "جديد", "صنعاء", new DateTime(2026, 12, 31), 15.3694, 44.1910);
            Check(id > 0, "add shipment, new id = " + id);

            System.Data.DataTable dt = svc.TrackShipment(id);
            Check(dt.Rows.Count == 1, "track shipment by id");
            Check(dt.Rows[0]["SenderName"].ToString() == "اختبار", "tracked sender name");

            System.Data.DataTable all = svc.GetAllShipments();
            Check(all.Rows.Count >= 4, "get all shipments (>= 3 seeds + 1 new), count = " + all.Rows.Count);

            System.Data.DataTable found = svc.SearchShipments(null, "اختبار", null, null, null);
            Check(found.Rows.Count == 1, "search by sender");

            bool ok = svc.UpdateShipmentLocation(id, "حجة", 15.6967, 43.5988);
            Check(ok, "update location");
            System.Data.DataTable dt2 = svc.TrackShipment(id);
            Check(dt2.Rows[0]["CurrentLocation"].ToString() == "حجة", "location updated to Hajjah");

            bool threw = false;
            try { svc.AddShipment("", "x", "جديد", null, DateTime.Today, null, null); }
            catch (ArgumentException) { threw = true; }
            Check(threw, "empty sender rejected");

            threw = false;
            try { svc.AddShipment("a", "b", "جديد", null, DateTime.Today, 100.0, 0); }
            catch (ArgumentException) { threw = true; }
            Check(threw, "latitude out of range rejected");

            Console.WriteLine("ALL SMOKE TESTS PASSED");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("SMOKE TEST FAILED: " + ex.ToString());
            return 1;
        }
    }

    static void Check(bool cond, string name)
    {
        Console.WriteLine((cond ? "PASS: " : "FAIL: ") + name);
        if (!cond)
        {
            throw new Exception("check failed: " + name);
        }
    }
}
