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
    public partial class AddShipmentForm : Form
    {
        public AddShipmentForm()
        {
            InitializeComponent();
            comboBoxStatus.Items.Add("جديد");
            comboBoxStatus.Items.Add("في الطريق");
            comboBoxStatus.Items.Add("تم التوصيل");

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // التحقق من التاريخ (إلزامي) والإحداثيات (اختيارية — الفارغ = null)
            DateTime shipmentDate;
            if (!DateTime.TryParse(txtShipmentDate.Text.Trim(), out shipmentDate))
            {
                MessageBox.Show("يرجى إدخال تاريخ صحيح للشحنة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double? latitude = null;
            double? longitude = null;

            if (!string.IsNullOrWhiteSpace(txtLatitude.Text))
            {
                double lat;
                if (!double.TryParse(txtLatitude.Text.Trim(), out lat))
                {
                    MessageBox.Show("خط العرض يجب أن يكون رقماً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                latitude = lat;
            }

            if (!string.IsNullOrWhiteSpace(txtLongitude.Text))
            {
                double lng;
                if (!double.TryParse(txtLongitude.Text.Trim(), out lng))
                {
                    MessageBox.Show("خط الطول يجب أن يكون رقماً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                longitude = lng;
            }

            // الحفظ عبر طبقة الأعمال (تتحقق من البيانات ثم تحفظ عبر DAL)
            try
            {
                int newId = new ShipmentService().AddShipment(
                    txtSender.Text.Trim(),
                    txtReceiver.Text.Trim(),
                    comboBoxStatus.Text,
                    txtCurrentLocation.Text.Trim(),
                    shipmentDate,
                    latitude,
                    longitude);

                MessageBox.Show("تم حفظ الشحنة بنجاح. رقم التتبع: " + newId, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // تفريغ الحقول
                txtSender.Text = "";
                txtReceiver.Text = "";
                comboBoxStatus.SelectedIndex = -1;
                txtCurrentLocation.Text = "";
                txtShipmentDate.Text = "";
                txtLatitude.Text = "";
                txtLongitude.Text = "";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ الشحنة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void txtCurrentLocation_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtShipmentDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLatitude_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLongitude_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
