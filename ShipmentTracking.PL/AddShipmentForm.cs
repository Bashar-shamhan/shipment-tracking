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


            // تأكد من إدخال جميع البيانات
            
          
            string SenderName = txtSender.Text;
            string receiver = txtReceiver.Text;
            string status = comboBoxStatus.Text;
            string CurrentLocation = txtCurrentLocation.Text;
            string ShipmentDate = txtShipmentDate.Text;
            double latitude = double.Parse(txtLatitude.Text);
            double longitude = double.Parse(txtLongitude.Text);


           

            // سلسلة الاتصال بقاعدة البيانات
            string connectionString = "Data Source=.\\SQLEXPRESS; Initial Catalog=ShipmentTrackingDB;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO Shipments (SenderName, ReceiverName, ShipmentStatus, CurrentLocation,ShipmentDate,Latitude,Longitude) " +
                                   "VALUES (@SenderName, @ReceiverName, @ShipmentStatus, @CurrentLocation,@ShipmentDate,@Latitude,@Longitude)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SenderName", txtSender.Text);
                    cmd.Parameters.AddWithValue("@ReceiverName", txtReceiver.Text);
                    cmd.Parameters.AddWithValue("@ShipmentStatus", comboBoxStatus.Text);
                    cmd.Parameters.AddWithValue("@CurrentLocation", txtCurrentLocation.Text);
                    cmd.Parameters.AddWithValue("@ShipmentDate", txtShipmentDate.Text);
                    cmd.Parameters.AddWithValue("@Latitude", txtLatitude.Text);
                    cmd.Parameters.AddWithValue("@Longitude", txtLongitude.Text);


                    cmd.ExecuteNonQuery();

                    MessageBox.Show("تم حفظ الشحنة بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // تفريغ الحقول
                    txtSender.Text = "";
                    txtReceiver.Text = "";
                    comboBoxStatus.SelectedIndex = -1;
                    txtCurrentLocation.Text = "";
                   txtShipmentDate.Text = "";
                    txtLatitude.Text = "";
                    txtLongitude.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء حفظ الشحنة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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

