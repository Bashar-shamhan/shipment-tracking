using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ShipmentTracking.PL
{
    public partial class Form1 : Form
    {

        public static string UserRole = "";            
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1) التحقق من إدخال البيانات
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("من فضلك أدخل اسم المستخدم وكلمة المرور.");
                return;
            }


            // 2) الاتصال بقاعدة البيانات والتحقق من المستخدم
            string connectionString = "Data Source=.\\SQLEXPRESS; Initial Catalog=ShipmentTrackingDB;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT Role
                                 FROM   Users
                                 WHERE  Username = @user
                                 AND    Password = @pass";   // يُفضَّل تخزين كلمة المرور مجزّأة (hashed)

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@pass", textBox2.Text.Trim());

                try
                {
                    conn.Open();
                    object roleObj = cmd.ExecuteScalar();  // يُرجِع الدور إذا وُجد صف واحد فقط

                    if (roleObj != null)                   // ✅ تسجيل الدخول ناجح
                    {
                        UserRole = roleObj.ToString();     // حفظ الدور في متغيّر عام
                        MessageBox.Show($"تم تسجيل الدخول كـ {UserRole}");

                        control main = new control();
                        main.Show();       // فتح واجهة التحكم
                        this.Hide();       // إخفاء شاشة الدخول
                    }
                    else                                    // ❌ فشل التحقق
                    {
                        MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في الاتصال بقاعدة البيانات:\n" + ex.Message);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    







private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}



