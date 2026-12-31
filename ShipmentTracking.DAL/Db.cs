using System;
using System.Configuration;
using System.Data.SqlClient;

namespace ShipmentTracking.DAL
{
    /// <summary>
    /// الوصول إلى سلسلة الاتصال من ملف تكوين التطبيق (App.config).
    /// الاسم المتوقع: ShipmentTrackingDB
    /// </summary>
    public static class Db
    {
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["ShipmentTrackingDB"];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new InvalidOperationException("سلسلة الاتصال 'ShipmentTrackingDB' غير موجودة في ملف التكوين (App.config).");
                }
                return settings.ConnectionString;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
