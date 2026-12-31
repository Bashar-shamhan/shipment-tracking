using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShipmentTracking.BLL;

namespace ShipmentTracking.PL
{
    public partial class FormTrackShipment : Form
    {
        public FormTrackShipment()
        {
            InitializeComponent();
        }

        private void txtTrackingNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTrack_Click(object sender, EventArgs e)
        {
            int shipmentId;
            if (!int.TryParse(txtTrackingNumber.Text.Trim(), out shipmentId))
            {
                MessageBox.Show("يرجى إدخال رقم تتبع صحيح.");
                return;
            }

            try
            {
                DataTable dt = new ShipmentService().TrackShipment(shipmentId);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("رقم التتبع غير موجود.");
                    return;
                }

                DataRow row = dt.Rows[0];
                lblSender.Text = "المرسل: " + row["SenderName"].ToString();
                lblReceiver.Text = "المستلم: " + row["ReceiverName"].ToString();
                lblStatus.Text = "الحالة: " + row["ShipmentStatus"].ToString();

                string locationText = "الموقع الحالي: " + row["CurrentLocation"].ToString();
                if (row["Latitude"] != DBNull.Value && row["Longitude"] != DBNull.Value)
                {
                    double lat = Convert.ToDouble(row["Latitude"]);
                    double lng = Convert.ToDouble(row["Longitude"]);
                    locationText += " (" + lat.ToString(CultureInfo.InvariantCulture) + ", " + lng.ToString(CultureInfo.InvariantCulture) + ")";
                }
                lblCurrentLocation.Text = locationText;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء التتبع: " + ex.Message);
            }
        }




        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblReceiver_Click(object sender, EventArgs e)
        {

        }

        private void lblCurrentLocation_Click(object sender, EventArgs e)
        {

        }
    }
}
