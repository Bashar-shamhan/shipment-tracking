namespace ShipmentTracking.PL
{
    partial class AddShipmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSaveShipment = new System.Windows.Forms.Button();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.txtTrackingNumber = new System.Windows.Forms.TextBox();
            this.txtSender = new System.Windows.Forms.TextBox();
            this.txtReceiver = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCurrentLocation = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtShipmentDate = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtLongitude = new System.Windows.Forms.TextBox();
            this.txtLatitude = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label1.Location = new System.Drawing.Point(963, 123);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "رقم التتبع";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label2.Location = new System.Drawing.Point(969, 301);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "اسم المستلم";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label3.Location = new System.Drawing.Point(966, 207);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "اسم المرسل";
            // 
            // btnSaveShipment
            // 
            this.btnSaveShipment.Font = new System.Drawing.Font("Tahoma", 13F);
            this.btnSaveShipment.Location = new System.Drawing.Point(436, 441);
            this.btnSaveShipment.Name = "btnSaveShipment";
            this.btnSaveShipment.Size = new System.Drawing.Size(158, 49);
            this.btnSaveShipment.TabIndex = 3;
            this.btnSaveShipment.Text = "حفظ الحالة";
            this.btnSaveShipment.UseVisualStyleBackColor = true;
            this.btnSaveShipment.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(157, 120);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(323, 21);
            this.comboBoxStatus.TabIndex = 4;
            this.comboBoxStatus.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txtTrackingNumber
            // 
            this.txtTrackingNumber.Location = new System.Drawing.Point(701, 123);
            this.txtTrackingNumber.Name = "txtTrackingNumber";
            this.txtTrackingNumber.Size = new System.Drawing.Size(203, 20);
            this.txtTrackingNumber.TabIndex = 5;
            this.txtTrackingNumber.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtSender
            // 
            this.txtSender.Location = new System.Drawing.Point(701, 207);
            this.txtSender.Name = "txtSender";
            this.txtSender.Size = new System.Drawing.Size(203, 20);
            this.txtSender.TabIndex = 6;
            this.txtSender.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtReceiver
            // 
            this.txtReceiver.Location = new System.Drawing.Point(701, 301);
            this.txtReceiver.Name = "txtReceiver";
            this.txtReceiver.Size = new System.Drawing.Size(203, 20);
            this.txtReceiver.TabIndex = 7;
            this.txtReceiver.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label4.Location = new System.Drawing.Point(506, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 23);
            this.label4.TabIndex = 8;
            this.label4.Text = "تحديد حالة";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label5.Location = new System.Drawing.Point(970, 375);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 34);
            this.label5.TabIndex = 9;
            this.label5.Text = "الموقع الحالي";
            // 
            // txtCurrentLocation
            // 
            this.txtCurrentLocation.Location = new System.Drawing.Point(701, 375);
            this.txtCurrentLocation.Name = "txtCurrentLocation";
            this.txtCurrentLocation.Size = new System.Drawing.Size(203, 20);
            this.txtCurrentLocation.TabIndex = 10;
            this.txtCurrentLocation.TextChanged += new System.EventHandler(this.txtCurrentLocation_TextChanged);
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label6.Location = new System.Drawing.Point(489, 197);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 30);
            this.label6.TabIndex = 11;
            this.label6.Text = "تاريخ الشحنه";
            // 
            // txtShipmentDate
            // 
            this.txtShipmentDate.Location = new System.Drawing.Point(206, 200);
            this.txtShipmentDate.Name = "txtShipmentDate";
            this.txtShipmentDate.Size = new System.Drawing.Size(233, 20);
            this.txtShipmentDate.TabIndex = 12;
            this.txtShipmentDate.TextChanged += new System.EventHandler(this.txtShipmentDate_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label7.Location = new System.Drawing.Point(494, 324);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(114, 22);
            this.label7.TabIndex = 13;
            this.label7.Text = "احداثيه العرض";
            // 
            // txtLongitude
            // 
            this.txtLongitude.Location = new System.Drawing.Point(216, 327);
            this.txtLongitude.Name = "txtLongitude";
            this.txtLongitude.Size = new System.Drawing.Size(223, 20);
            this.txtLongitude.TabIndex = 14;
            this.txtLongitude.TextChanged += new System.EventHandler(this.txtLongitude_TextChanged);
            // 
            // txtLatitude
            // 
            this.txtLatitude.Location = new System.Drawing.Point(206, 267);
            this.txtLatitude.Name = "txtLatitude";
            this.txtLatitude.Size = new System.Drawing.Size(233, 20);
            this.txtLatitude.TabIndex = 15;
            this.txtLatitude.TextChanged += new System.EventHandler(this.txtLatitude_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label8.Location = new System.Drawing.Point(503, 267);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 22);
            this.label8.TabIndex = 16;
            this.label8.Text = "احدثيه الطول";
            // 
            // AddShipmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ShipmentTracking.PL.Properties.Resources.images__5_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1105, 518);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtLatitude);
            this.Controls.Add(this.txtLongitude);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtShipmentDate);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtCurrentLocation);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtReceiver);
            this.Controls.Add(this.txtSender);
            this.Controls.Add(this.txtTrackingNumber);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.btnSaveShipment);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "AddShipmentForm";
            this.Text = "AddShipmentForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSaveShipment;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.TextBox txtTrackingNumber;
        private System.Windows.Forms.TextBox txtSender;
        private System.Windows.Forms.TextBox txtReceiver;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCurrentLocation;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtShipmentDate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtLongitude;
        private System.Windows.Forms.TextBox txtLatitude;
        private System.Windows.Forms.Label label8;
    }
}