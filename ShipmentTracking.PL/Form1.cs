using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShipmentTracking.BLL;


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

            // 2) تسجيل الدخول عبر طبقة الأعمال (تقارن SHA-256، لا كلمات مرور صريحة)
            try
            {
                string role = new AuthService().Login(textBox1.Text.Trim(), textBox2.Text);

                if (role != null)                   // ✅ تسجيل الدخول ناجح
                {
                    UserRole = role;                // حفظ الدور في متغيّر عام
                    MessageBox.Show($"تم تسجيل الدخول كـ {UserRole}");

                    control main = new control();
                    main.Show();       // فتح واجهة التحكم
                    this.Hide();       // إخفاء شاشة الدخول
                }
                else                                // ❌ فشل التحقق
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الاتصال بقاعدة البيانات:\n" + ex.Message);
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
