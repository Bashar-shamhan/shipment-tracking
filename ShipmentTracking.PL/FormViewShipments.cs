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
         string connectionString = "Data Source=.\\SQLEXPRESS; Initial Catalog=ShipmentTrackingDB;Integrated Security=True";   
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ShipmentID, SenderName, ReceiverName, ShipmentStatus, CurrentLocation ,ShipmentDate, Latitude,Longitude FROM Shipments";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewShipments.DataSource = dt;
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
            string connectionString = "Data Source=.\\SQLEXPRESS; Initial Catalog=ShipmentTrackingDB;Integrated Security=True";

            string shipmentID = txtTrackingNumber.Text; // رقم التتبع
            string newLocation = txtNewLocation.Text;   // الموقع الجديد

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE Shipments SET CurrentLocation = @NewLocation WHERE ShipmentID = @ShipmentID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NewLocation", newLocation);
                    cmd.Parameters.AddWithValue("@ShipmentID", shipmentID);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("تم تحديث الموقع الحالي بنجاح.");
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
}

