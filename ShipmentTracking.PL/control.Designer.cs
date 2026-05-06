namespace ShipmentTracking.PL
{
    partial class control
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
            this.bhju = new System.Windows.Forms.Button();
            this.desy = new System.Windows.Forms.Button();
            this.bfsew = new System.Windows.Forms.Button();
            this.vcsd = new System.Windows.Forms.Button();
            this.exey = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bhju
            // 
            this.bhju.BackColor = System.Drawing.Color.DarkTurquoise;
            this.bhju.Font = new System.Drawing.Font("Tahoma", 20F);
            this.bhju.Location = new System.Drawing.Point(681, 88);
            this.bhju.Name = "bhju";
            this.bhju.Size = new System.Drawing.Size(169, 104);
            this.bhju.TabIndex = 0;
            this.bhju.Text = "اضافة شحنة";
            this.bhju.UseVisualStyleBackColor = false;
            this.bhju.Click += new System.EventHandler(this.bhju_Click);
            // 
            // desy
            // 
            this.desy.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.desy.Font = new System.Drawing.Font("Tahoma", 20F);
            this.desy.Location = new System.Drawing.Point(404, 88);
            this.desy.Name = "desy";
            this.desy.Size = new System.Drawing.Size(184, 104);
            this.desy.TabIndex = 1;
            this.desy.Text = "تتبع شحنه";
            this.desy.UseVisualStyleBackColor = false;
            this.desy.Click += new System.EventHandler(this.desy_Click);
            // 
            // bfsew
            // 
            this.bfsew.BackColor = System.Drawing.SystemColors.Info;
            this.bfsew.Font = new System.Drawing.Font("Tahoma", 15F);
            this.bfsew.Location = new System.Drawing.Point(404, 255);
            this.bfsew.Name = "bfsew";
            this.bfsew.Size = new System.Drawing.Size(184, 96);
            this.bfsew.TabIndex = 2;
            this.bfsew.Text = "عرض كل الشحنات";
            this.bfsew.UseVisualStyleBackColor = false;
            this.bfsew.Click += new System.EventHandler(this.bfsew_Click);
            // 
            // vcsd
            // 
            this.vcsd.BackColor = System.Drawing.SystemColors.HotTrack;
            this.vcsd.Font = new System.Drawing.Font("Tahoma", 17F);
            this.vcsd.Location = new System.Drawing.Point(681, 255);
            this.vcsd.Name = "vcsd";
            this.vcsd.Size = new System.Drawing.Size(169, 96);
            this.vcsd.TabIndex = 3;
            this.vcsd.Text = "بحث عن شحنه";
            this.vcsd.UseVisualStyleBackColor = false;
            this.vcsd.Click += new System.EventHandler(this.vcsd_Click);
            // 
            // exey
            // 
            this.exey.BackColor = System.Drawing.Color.LawnGreen;
            this.exey.Font = new System.Drawing.Font("Tahoma", 20F);
            this.exey.ForeColor = System.Drawing.Color.Black;
            this.exey.Location = new System.Drawing.Point(143, 88);
            this.exey.Name = "exey";
            this.exey.Size = new System.Drawing.Size(192, 104);
            this.exey.TabIndex = 4;
            this.exey.Text = "تسجيل الخروج";
            this.exey.UseVisualStyleBackColor = false;
            this.exey.Click += new System.EventHandler(this.exey_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 30F);
            this.label1.ForeColor = System.Drawing.Color.Cornsilk;
            this.label1.Location = new System.Drawing.Point(348, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(331, 48);
            this.label1.TabIndex = 5;
            this.label1.Text = "نظام تتبع الشحنات";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Tahoma", 13F);
            this.button1.Location = new System.Drawing.Point(143, 255);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(192, 96);
            this.button1.TabIndex = 6;
            this.button1.Text = "تتبع عبر الخرئيط";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // control
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkBlue;
            this.ClientSize = new System.Drawing.Size(999, 493);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.exey);
            this.Controls.Add(this.vcsd);
            this.Controls.Add(this.bfsew);
            this.Controls.Add(this.desy);
            this.Controls.Add(this.bhju);
            this.Name = "control";
            this.Text = "control";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bhju;
        private System.Windows.Forms.Button desy;
        private System.Windows.Forms.Button bfsew;
        private System.Windows.Forms.Button vcsd;
        private System.Windows.Forms.Button exey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}