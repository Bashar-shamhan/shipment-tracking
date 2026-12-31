using System.Data;
using System.Data.SqlClient;

namespace ShipmentTracking.DAL
{
    /// <summary>
    /// طبقة الوصول إلى بيانات المستخدمين.
    /// لا تقارن كلمات المرور هنا — تعيد الهاش المخزن فقط،
    /// والمقارنة تتم في طبقة BLL (AuthService).
    /// </summary>
    public class UserDal
    {
        /// <summary>
        /// يعيد الهاش المخزن والدور لاسم مستخدم، أو false إن لم يوجد المستخدم.
        /// </summary>
        public bool TryGetUser(string username, out string passwordHash, out string role)
        {
            passwordHash = null;
            role = null;

            using (SqlConnection conn = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT PasswordHash, Role FROM Users WHERE Username = @Username", conn))
            {
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return false;
                    }
                    passwordHash = reader["PasswordHash"].ToString();
                    role = reader["Role"].ToString();
                    return true;
                }
            }
        }
    }
}
