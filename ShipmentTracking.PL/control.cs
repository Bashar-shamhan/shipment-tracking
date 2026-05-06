using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShipmentTracking.PL
{
    public partial class control : Form
    {
        public control()
        {
            InitializeComponent();
            if (Form1.UserRole == "Admin")
            {
                // المدير يرى كل شيء (لا تغييرات)
            }
            else if (Form1.UserRole == "DataEntry")
            {
                bhju.Enabled = false;
                desy.Visible = false;
            }
            else if (Form1.UserRole == "Employee")
            {
                vcsd.Enabled = false;
                bfsew.Visible = false;
                exey.Visible = false;

            }



        }

        private void bhju_Click(object sender, EventArgs e)
        {
            AddShipmentForm addForm = new AddShipmentForm();
            addForm.Show();

        }

        private void desy_Click(object sender, EventArgs e)
        {
            FormTrackShipment trackForm = new FormTrackShipment();
            trackForm.Show();

        }

        private void vcsd_Click(object sender, EventArgs e)
        {
            formSerche searchFrom = new formSerche();
            searchFrom.Show();

        }

        private void bfsew_Click(object sender, EventArgs e)
        {
            FormViewShipments viewForm = new FormViewShipments();
            viewForm.Show();

        }

        private void exey_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 LoginForm = new Form1();
            LoginForm.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            fromwab viewForm = new fromwab();
            viewForm.Show();

        }
    }
}
