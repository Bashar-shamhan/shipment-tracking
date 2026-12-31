using System;
using System.Data;
using ShipmentTracking.DAL;

namespace ShipmentTracking.BLL
{
    /// <summary>
    /// منطق أعمال الشحنات: التحقق من البيانات قبل الحفظ،
    /// ثم تمريرها إلى طبقة DAL. كل الأخطاء برسائل عربية.
    /// </summary>
    public class ShipmentService
    {
        private static readonly string[] ValidStatuses = { "جديد", "في الطريق", "تم التوصيل" };

        private readonly ShipmentDal _dal = new ShipmentDal();

        /// <summary>
        /// إضافة شحنة جديدة بعد التحقق. الإحداثيات اختيارية (فارغ = null).
        /// يعيد رقم التتبع الجديد (ShipmentID).
        /// </summary>
        public int AddShipment(string sender, string receiver, string status, string location, DateTime shipmentDate, double? latitude, double? longitude)
        {
            if (string.IsNullOrWhiteSpace(sender))
            {
                throw new ArgumentException("اسم المرسل إلزامي.");
            }
            if (string.IsNullOrWhiteSpace(receiver))
            {
                throw new ArgumentException("اسم المستلم إلزامي.");
            }

            string cleanStatus = status == null ? null : status.Trim();
            if (Array.IndexOf(ValidStatuses, cleanStatus) < 0)
            {
                throw new ArgumentException("الحالة يجب أن تكون: جديد أو في الطريق أو تم التوصيل.");
            }
            if (shipmentDate == default(DateTime))
            {
                throw new ArgumentException("تاريخ الشحنة غير صحيح.");
            }
            if (latitude.HasValue && (latitude.Value < -90 || latitude.Value > 90))
            {
                throw new ArgumentException("خط العرض يجب أن يكون بين -90 و 90.");
            }
            if (longitude.HasValue && (longitude.Value < -180 || longitude.Value > 180))
            {
                throw new ArgumentException("خط الطول يجب أن يكون بين -180 و 180.");
            }

            Shipment shipment = new Shipment
            {
                SenderName = sender.Trim(),
                ReceiverName = receiver.Trim(),
                ShipmentStatus = cleanStatus,
                CurrentLocation = string.IsNullOrWhiteSpace(location) ? null : location.Trim(),
                ShipmentDate = shipmentDate.Date,
                Latitude = latitude,
                Longitude = longitude
            };
            return _dal.Add(shipment);
        }

        /// <summary>تتبع شحنة برقمها (صف واحد أو لا شيء).</summary>
        public DataTable TrackShipment(int shipmentId)
        {
            if (shipmentId <= 0)
            {
                throw new ArgumentException("رقم التتبع يجب أن يكون رقماً صحيحاً أكبر من صفر.");
            }
            return _dal.GetById(shipmentId);
        }

        /// <summary>بحث مرن: أي معامل null يُتجاهل.</summary>
        public DataTable SearchShipments(int? shipmentId, string sender, string receiver, string status, DateTime? date)
        {
            if (shipmentId.HasValue && shipmentId.Value <= 0)
            {
                throw new ArgumentException("رقم التتبع يجب أن يكون رقماً صحيحاً أكبر من صفر.");
            }
            return _dal.Search(shipmentId, sender, receiver, status, date);
        }

        /// <summary>كل الشحنات.</summary>
        public DataTable GetAllShipments()
        {
            return _dal.GetAll();
        }

        /// <summary>
        /// تحديث الموقع الحالي لشحنة.
        /// إن أُعطيت الإحداثيات تُحدَّث مع نص الموقع معاً،
        /// وإن كانت null يبقى نص الموقع وحده هو ما يتغير.
        /// يعيد true إن وُجدت الشحنة وحُدّثت.
        /// </summary>
        public bool UpdateShipmentLocation(int shipmentId, string location, double? latitude, double? longitude)
        {
            if (shipmentId <= 0)
            {
                throw new ArgumentException("رقم التتبع يجب أن يكون رقماً صحيحاً أكبر من صفر.");
            }
            if (string.IsNullOrWhiteSpace(location))
            {
                throw new ArgumentException("الموقع الجديد إلزامي.");
            }
            if (latitude.HasValue && (latitude.Value < -90 || latitude.Value > 90))
            {
                throw new ArgumentException("خط العرض يجب أن يكون بين -90 و 90.");
            }
            if (longitude.HasValue && (longitude.Value < -180 || longitude.Value > 180))
            {
                throw new ArgumentException("خط الطول يجب أن يكون بين -180 و 180.");
            }
            return _dal.UpdateLocation(shipmentId, location.Trim(), latitude, longitude) > 0;
        }
    }
}
