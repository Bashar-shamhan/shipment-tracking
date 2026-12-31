using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace ShipmentTracking.DAL
{
    /// <summary>
    /// طبقة الوصول إلى بيانات الشحنات.
    /// كل الاستعلامات بمعاملات (Parameters) — بلا تركيب نصي لقيم المستخدم.
    /// </summary>
    public class ShipmentDal
    {
        private const string SelectColumns = "ShipmentID, SenderName, ReceiverName, ShipmentStatus, CurrentLocation, ShipmentDate, Latitude, Longitude";

        /// <summary>شحنة واحدة برقم التتبع (صف واحد أو لا شيء).</summary>
        public DataTable GetById(int shipmentId)
        {
            using (SqlConnection conn = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT " + SelectColumns + " FROM Shipments WHERE ShipmentID = @ShipmentID", conn))
            {
                cmd.Parameters.Add("@ShipmentID", SqlDbType.Int).Value = shipmentId;
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>كل الشحنات.</summary>
        public DataTable GetAll()
        {
            using (SqlConnection conn = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT " + SelectColumns + " FROM Shipments ORDER BY ShipmentID", conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        /// <summary>
        /// بحث مرن: أي معامل null أو فارغ يُتجاهل.
        /// التاريخ يقارن باليوم فقط (يتجاهل الوقت).
        /// </summary>
        public DataTable Search(int? shipmentId, string sender, string receiver, string status, DateTime? date)
        {
            StringBuilder query = new StringBuilder("SELECT " + SelectColumns + " FROM Shipments WHERE 1 = 1");

            using (SqlConnection conn = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;

                if (shipmentId.HasValue)
                {
                    query.Append(" AND ShipmentID = @ShipmentID");
                    cmd.Parameters.Add("@ShipmentID", SqlDbType.Int).Value = shipmentId.Value;
                }
                if (!string.IsNullOrWhiteSpace(sender))
                {
                    query.Append(" AND SenderName LIKE @SenderName");
                    cmd.Parameters.Add("@SenderName", SqlDbType.NVarChar, 100).Value = "%" + sender.Trim() + "%";
                }
                if (!string.IsNullOrWhiteSpace(receiver))
                {
                    query.Append(" AND ReceiverName LIKE @ReceiverName");
                    cmd.Parameters.Add("@ReceiverName", SqlDbType.NVarChar, 100).Value = "%" + receiver.Trim() + "%";
                }
                if (!string.IsNullOrWhiteSpace(status))
                {
                    query.Append(" AND ShipmentStatus = @Status");
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status.Trim();
                }
                if (date.HasValue)
                {
                    query.Append(" AND CAST(ShipmentDate AS DATE) = @ShipmentDate");
                    cmd.Parameters.Add("@ShipmentDate", SqlDbType.Date).Value = date.Value.Date;
                }

                cmd.CommandText = query.ToString();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>إضافة شحنة جديدة، ويعيد رقم التتبع الجديد (ShipmentID).</summary>
        public int Add(Shipment shipment)
        {
            const string query = "INSERT INTO Shipments (SenderName, ReceiverName, ShipmentStatus, CurrentLocation, ShipmentDate, Latitude, Longitude) " +
                                 "VALUES (@SenderName, @ReceiverName, @ShipmentStatus, @CurrentLocation, @ShipmentDate, @Latitude, @Longitude); " +
                                 "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection conn = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@SenderName", SqlDbType.NVarChar, 100).Value = shipment.SenderName;
                cmd.Parameters.Add("@ReceiverName", SqlDbType.NVarChar, 100).Value = shipment.ReceiverName;
                cmd.Parameters.Add("@ShipmentStatus", SqlDbType.NVarChar, 20).Value = shipment.ShipmentStatus;
                cmd.Parameters.Add("@CurrentLocation", SqlDbType.NVarChar, 100).Value = (object)shipment.CurrentLocation ?? DBNull.Value;
                cmd.Parameters.Add("@ShipmentDate", SqlDbType.Date).Value = shipment.ShipmentDate.Date;
                cmd.Parameters.Add("@Latitude", SqlDbType.Float).Value = (object)shipment.Latitude ?? DBNull.Value;
                cmd.Parameters.Add("@Longitude", SqlDbType.Float).Value = (object)shipment.Longitude ?? DBNull.Value;

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// تحديث الموقع الحالي لشحنة.
        /// إن أُعطيت الإحداثيات تُحدَّث مع نص الموقع في الاستعلام نفسه،
        /// وإن كانت null يبقى نص الموقع وحده هو ما يتغير (لا تُمسح الإحداثيات القديمة).
        /// يعيد عدد الصفوف المتأثرة (0 تعني: رقم التتبع غير موجود).
        /// </summary>
        public int UpdateLocation(int shipmentId, string location, double? latitude, double? longitude)
        {
            string query;
            if (latitude.HasValue && longitude.HasValue)
            {
                query = "UPDATE Shipments SET CurrentLocation = @Location, Latitude = @Latitude, Longitude = @Longitude WHERE ShipmentID = @ShipmentID";
            }
            else
            {
                query = "UPDATE Shipments SET CurrentLocation = @Location WHERE ShipmentID = @ShipmentID";
            }

            using (SqlConnection conn = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Location", SqlDbType.NVarChar, 100).Value = location;
                if (latitude.HasValue && longitude.HasValue)
                {
                    cmd.Parameters.Add("@Latitude", SqlDbType.Float).Value = latitude.Value;
                    cmd.Parameters.Add("@Longitude", SqlDbType.Float).Value = longitude.Value;
                }
                cmd.Parameters.Add("@ShipmentID", SqlDbType.Int).Value = shipmentId;

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
