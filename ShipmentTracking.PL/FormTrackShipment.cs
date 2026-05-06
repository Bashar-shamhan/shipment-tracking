using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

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
            if (int.TryParse(txtTrackingNumber.Text, out shipmentId))
            {
                string connectionString = "Data Source=.\\SQLEXPRESS; Initial Catalog=ShipmentTrackingDB;Integrated Security=True";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT SenderName, ReceiverName, ShipmentStatus, CurrentLocation,ShipmentDate FROM Shipments WHERE ShipmentID = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", shipmentId);

                    try
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lblSender.Text = "المرسل: " + reader["SenderName"].ToString();
                            lblReceiver.Text = "المستلم: " + reader["ReceiverName"].ToString();
                            lblStatus.Text = "الحالة: " + reader["ShipmentStatus"].ToString();
                            lblCurrentLocation.Text = "الموقع الحالي: " + reader["CurrentLocation"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("رقم التتبع غير موجود.");
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء التتبع: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("يرجى إدخال رقم تتبع صحيح.");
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
