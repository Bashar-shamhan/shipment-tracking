using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using DGVPrinterHelper;
using System.Windows.Forms;

namespace ShipmentTracking.PL
{
    public partial class formSerche : Form
    {
        public formSerche()
        {
            InitializeComponent();
            cmbStatus.Items.Add("جديد");
            cmbStatus.Items.Add("في الطريق");
            cmbStatus.Items.Add("تم التوصيل");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=.\\SQLEXPRESS; Initial Catalog=ShipmentTrackingDB;Integrated Security=True";
            string query = "SELECT * FROM Shipments WHERE 1=1";
            List<SqlParameter> parameters = new List<SqlParameter>();

            // برقم التتبع
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                query += " AND ShipmentID = @ShipmentID";
                parameters.Add(new SqlParameter("@ShipmentID", textBox1.Text));
            }

            // باسم المرسل
            if (!string.IsNullOrWhiteSpace(textBox3.Text))
            {
                query += " AND SenderName LIKE @SenderName";
                parameters.Add(new SqlParameter("@SenderName", "%" + textBox3.Text + "%"));
            }

            // باسم المستلم
            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                query += " AND ReceiverName LIKE @ReceiverName";
                parameters.Add(new SqlParameter("@ReceiverName", "%" + textBox2.Text + "%"));
            }

            // بالحالة
            if (!string.IsNullOrWhiteSpace(cmbStatus.Text))
            {
                query += " AND ShipmentStatus LIKE @Status";
                parameters.Add(new SqlParameter("@Status", "%" + cmbStatus.Text + "%"));
            }

            // بالتاريخ (التأكد إن التاريخ مفعل باستخدام Checked)
            if (dtpDate.Checked)
            {
                query += " AND CAST(ShipmentDate AS DATE) = @ShipmentDate";
                parameters.Add(new SqlParameter("@ShipmentDate", dtpDate.Value.Date));
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddRange(parameters.ToArray());
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }


        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "قائمة الشحنات";
            printer.SubTitle = $"تاريخ الطباعة: {DateTime.Now.ToShortDateString()}";
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.Footer = "نظام تتبع الشحنات";
            printer.FooterSpacing = 15;
            printer.PrintDataGridView(dataGridView1); // عدّل الاسم إذا جدولك له اسم مختلف

        }
    }
}
