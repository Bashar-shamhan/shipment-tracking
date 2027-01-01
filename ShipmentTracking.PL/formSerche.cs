using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DGVPrinterHelper;
using System.Windows.Forms;
using ShipmentTracking.BLL;

namespace ShipmentTracking.PL
{
    public partial class formSerche : Form
    {
        public formSerche()
        {
            InitializeComponent();
            // التاريخ معيار اختياري: يبدأ غير مفعّل، لأن DateTimePicker يبدأ
            // بخانة الاختيار مفعّلة فيُصفّي البحث على "اليوم" بصمت، فيفشل
            // البحث باسم المرسل عن أي شحنة من يوم سابق. يفعّله المستخدم
            // بتأشير الخانة حين يريد فعلاً التصفية حسب التاريخ.
            dtpDate.Checked = false;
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
            // برقم التتبع (إن أُدخل — ويجب أن يكون رقماً صحيحاً)
            int? shipmentId = null;
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                int parsedId;
                if (!int.TryParse(textBox1.Text.Trim(), out parsedId))
                {
                    MessageBox.Show("رقم التتبع يجب أن يكون رقماً صحيحاً.");
                    return;
                }
                shipmentId = parsedId;
            }

            // باقي المعايير اختيارية — الفارغ يُتجاهل
            string senderName = string.IsNullOrWhiteSpace(textBox3.Text) ? null : textBox3.Text.Trim();
            string receiver = string.IsNullOrWhiteSpace(textBox2.Text) ? null : textBox2.Text.Trim();
            string status = string.IsNullOrWhiteSpace(cmbStatus.Text) ? null : cmbStatus.Text.Trim();
            DateTime? date = dtpDate.Checked ? (DateTime?)dtpDate.Value.Date : null;

            try
            {
                dataGridView1.DataSource = new ShipmentService().SearchShipments(shipmentId, senderName, receiver, status, date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء البحث:\n" + ex.Message);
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
