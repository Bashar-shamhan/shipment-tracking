using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ShipmentTracking.PL
{
    public partial class fromwab : Form
    {
        public fromwab()
        {
            InitializeComponent();
        }

        private void rtgfd_Click(object sender, EventArgs e)
        {
            string trackNumber = textb.Text.Trim();

            if (trackNumber == "")
            {
                MessageBox.Show("يرجى إدخال رقم التتبع");
                return;
            }

            try
            {
                string connectionString = "Data Source=.\\SQLEXPRESS; Initial Catalog=ShipmentTrackingDB;Integrated Security=True";
                using (SqlConnection con = new SqlConnection(connectionString))
              //  using (SqlConnection con = new SqlConnection("your_connection_string_here"))
                {
                    con.Open();
                    string query = "SELECT latitude, longitude FROM Shipments WHERE shipmentID = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", trackNumber);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string latitude = reader["latitude"].ToString();
                        string longitude = reader["longitude"].ToString();
                     //   MessageBox.Show("Latitude:" + latitude + "\nLongitude:" + longitude + "\nURL:" url);

                        // عرض الخريطة
                        string url = $"https://www.google.com/maps/search/?api=1&query={latitude},{longitude}";
                        webMap.Navigate(url);
                    }
                    else
                    {
                        MessageBox.Show("لم يتم العثور على الشحنة.");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void fromwab_Load(object sender, EventArgs e)
        {
            string appName = System.IO.Path.GetFileName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            Registry.SetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION",
                appName,
                11001,
                RegistryValueKind.DWord
            );

        }
    }
}

        
    

    

