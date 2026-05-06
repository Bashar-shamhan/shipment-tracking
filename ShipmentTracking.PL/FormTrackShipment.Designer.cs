namespace ShipmentTracking.PL
{
    partial class FormTrackShipment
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
            this.btnTrack = new System.Windows.Forms.Button();
            this.txtTrackingNumber = new System.Windows.Forms.TextBox();
            this.lblSender = new System.Windows.Forms.Label();
            this.lblReceiver = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCurrentLocation = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label1.Location = new System.Drawing.Point(935, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "ادخل رقم التتبع";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnTrack
            // 
            this.btnTrack.BackColor = System.Drawing.Color.Cyan;
            this.btnTrack.Font = new System.Drawing.Font("Tahoma", 13F);
            this.btnTrack.Location = new System.Drawing.Point(572, 377);
            this.btnTrack.Name = "btnTrack";
            this.btnTrack.Size = new System.Drawing.Size(115, 48);
            this.btnTrack.TabIndex = 1;
            this.btnTrack.Text = "تتبع الشحنة";
            this.btnTrack.UseVisualStyleBackColor = false;
            this.btnTrack.Click += new System.EventHandler(this.btnTrack_Click);
            // 
            // txtTrackingNumber
            // 
            this.txtTrackingNumber.Location = new System.Drawing.Point(572, 136);
            this.txtTrackingNumber.Name = "txtTrackingNumber";
            this.txtTrackingNumber.Size = new System.Drawing.Size(319, 20);
            this.txtTrackingNumber.TabIndex = 2;
            this.txtTrackingNumber.TextChanged += new System.EventHandler(this.txtTrackingNumber_TextChanged);
            // 
            // lblSender
            // 
            this.lblSender.Location = new System.Drawing.Point(156, 66);
            this.lblSender.Name = "lblSender";
            this.lblSender.Size = new System.Drawing.Size(273, 42);
            this.lblSender.TabIndex = 3;
            this.lblSender.Click += new System.EventHandler(this.lblResult_Click);
            // 
            // lblReceiver
            // 
            this.lblReceiver.Location = new System.Drawing.Point(159, 164);
            this.lblReceiver.Name = "lblReceiver";
            this.lblReceiver.Size = new System.Drawing.Size(270, 42);
            this.lblReceiver.TabIndex = 5;
            this.lblReceiver.Click += new System.EventHandler(this.lblReceiver_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(159, 252);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(270, 46);
            this.lblStatus.TabIndex = 6;
            // 
            // lblCurrentLocation
            // 
            this.lblCurrentLocation.Location = new System.Drawing.Point(159, 377);
            this.lblCurrentLocation.Name = "lblCurrentLocation";
            this.lblCurrentLocation.Size = new System.Drawing.Size(270, 48);
            this.lblCurrentLocation.TabIndex = 7;
            this.lblCurrentLocation.Click += new System.EventHandler(this.lblCurrentLocation_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Tahoma", 25F);
            this.label2.Location = new System.Drawing.Point(451, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(355, 49);
            this.label2.TabIndex = 8;
            this.label2.Text = "واجهة تتبع الشحنات";
            // 
            // FormTrackShipment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ShipmentTracking.PL.Properties.Resources.images__6_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1139, 519);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblCurrentLocation);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblReceiver);
            this.Controls.Add(this.lblSender);
            this.Controls.Add(this.txtTrackingNumber);
            this.Controls.Add(this.btnTrack);
            this.Controls.Add(this.label1);
            this.Name = "FormTrackShipment";
            this.Text = "FormTrackShipment";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTrack;
        private System.Windows.Forms.TextBox txtTrackingNumber;
        private System.Windows.Forms.Label lblSender;
        private System.Windows.Forms.Label lblReceiver;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCurrentLocation;
        private System.Windows.Forms.Label label2;
    }
}