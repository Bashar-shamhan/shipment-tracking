using System;

namespace ShipmentTracking.DAL
{
    /// <summary>
    /// نموذج الشحنة — يطابق جدول Shipments في قاعدة البيانات.
    /// الإحداثيات اختيارية (null تعني: لا توجد إحداثيات مسجلة).
    /// </summary>
    public class Shipment
    {
        public int ShipmentID { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string ShipmentStatus { get; set; }
        public string CurrentLocation { get; set; }
        public DateTime ShipmentDate { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
