using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Windows.Forms;
using ShipmentTracking.BLL;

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

            int shipmentId;
            if (!int.TryParse(trackNumber, out shipmentId))
            {
                MessageBox.Show("يرجى إدخال رقم تتبع صحيح.");
                return;
            }

            try
            {
                DataTable dt = new ShipmentService().TrackShipment(shipmentId);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("لم يتم العثور على الشحنة.");
                    return;
                }

                DataRow row = dt.Rows[0];
                if (row["Latitude"] == DBNull.Value || row["Longitude"] == DBNull.Value)
                {
                    MessageBox.Show("لا توجد إحداثيات GPS مسجلة لهذه الشحنة.");
                    return;
                }

                double latitude = Convert.ToDouble(row["Latitude"]);
                double longitude = Convert.ToDouble(row["Longitude"]);

                // عرض الخريطة (تنسيق ثابت النقطة العشرية ليعمل الرابط في كل لغة نظام)
                string url = "https://www.google.com/maps/search/?api=1&query="
                    + latitude.ToString(CultureInfo.InvariantCulture) + ","
                    + longitude.ToString(CultureInfo.InvariantCulture);
                webMap.Navigate(url);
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
