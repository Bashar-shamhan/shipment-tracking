using System;
using System.Security.Cryptography;
using System.Text;
using ShipmentTracking.DAL;

namespace ShipmentTracking.BLL
{
    /// <summary>
    /// تسجيل الدخول: يجلب الهاش المخزن من DAL ويقارنه بـ SHA-256
    /// لكلمة المرور المدخلة (UTF-8 ثم hex صغير).
    /// لا تُقارن كلمات المرور نصاً صريحاً في أي مكان.
    /// </summary>
    public class AuthService
    {
        private readonly UserDal _userDal = new UserDal();

        /// <summary>
        /// يعيد الدور (Admin أو DataEntry أو Employee) عند نجاح الدخول،
        /// أو null عند فشل التحقق (مستخدم غير موجود أو كلمة مرور خاطئة).
        /// </summary>
        public string Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            string storedHash;
            string role;
            if (!_userDal.TryGetUser(username.Trim(), out storedHash, out role))
            {
                return null;
            }

            string enteredHash = ComputeSha256Hash(password);
            if (string.Equals(storedHash, enteredHash, StringComparison.Ordinal))
            {
                return role;
            }
            return null;
        }

        /// <summary>SHA-256 لكلمة المرور (UTF-8 ثم hex صغير) — كما في بذور قاعدة البيانات.</summary>
        public static string ComputeSha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
