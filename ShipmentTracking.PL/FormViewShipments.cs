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
    public partial class FormViewShipments : Form
    {
        public FormViewShipments()
        {
            InitializeComponent();
        }

        private void dataGridViewShipments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoadShipments_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewShipments.DataSource = new ShipmentService().GetAllShipments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الشحنات:\n" + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdateLocation_Click(object sender, EventArgs e)
        {
            int shipmentId;
            if (!int.TryParse(txtTrackingNumber.Text.Trim(), out shipmentId))
            {
                MessageBox.Show("يرجى إدخال رقم تتبع صحيح.");
                return;
            }

            string newLocation = txtNewLocation.Text.Trim();
            if (string.IsNullOrWhiteSpace(newLocation))
            {
                MessageBox.Show("يرجى إدخال الموقع الجديد.");
                return;
            }

            // هذا النموذج بلا حقلي إحداثيات، فيُحدَّث نص الموقع وحده
            // وتبقى الإحداثيات المسجلة كما هي (لا تُمسح).
            try
            {
                bool updated = new ShipmentService().UpdateShipmentLocation(shipmentId, newLocation, null, null);

                if (updated)
                {
                    MessageBox.Show("تم تحديث الموقع الحالي بنجاح.");
                    btnLoadShipments_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("رقم التتبع غير موجود.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء التحديث:\n" + ex.Message);
            }
        }


    }
}
