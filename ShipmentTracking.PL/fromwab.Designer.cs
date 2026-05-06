namespace ShipmentTracking.PL
{
    partial class fromwab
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
            this.rtgfd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textb = new System.Windows.Forms.TextBox();
            this.webMap = new System.Windows.Forms.WebBrowser();
            this.SuspendLayout();
            // 
            // rtgfd
            // 
            this.rtgfd.Font = new System.Drawing.Font("Tahoma", 13F);
            this.rtgfd.Location = new System.Drawing.Point(947, 333);
            this.rtgfd.Name = "rtgfd";
            this.rtgfd.Size = new System.Drawing.Size(153, 54);
            this.rtgfd.TabIndex = 0;
            this.rtgfd.Text = "تتبع بالخريطة";
            this.rtgfd.UseVisualStyleBackColor = true;
            this.rtgfd.Click += new System.EventHandler(this.rtgfd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label1.Location = new System.Drawing.Point(1108, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 22);
            this.label1.TabIndex = 2;
            this.label1.Text = "رقم التتبع";
            // 
            // textb
            // 
            this.textb.Location = new System.Drawing.Point(903, 128);
            this.textb.Name = "textb";
            this.textb.Size = new System.Drawing.Size(164, 20);
            this.textb.TabIndex = 3;
            // 
            // webMap
            // 
            this.webMap.Location = new System.Drawing.Point(3, 12);
            this.webMap.MinimumSize = new System.Drawing.Size(20, 20);
            this.webMap.Name = "webMap";
            this.webMap.Size = new System.Drawing.Size(880, 588);
            this.webMap.TabIndex = 4;
            // 
            // fromwab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1197, 612);
            this.Controls.Add(this.webMap);
            this.Controls.Add(this.textb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rtgfd);
            this.Name = "fromwab";
            this.Text = "fromwab";
            this.Load += new System.EventHandler(this.fromwab_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button rtgfd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textb;
        private System.Windows.Forms.WebBrowser webMap;
    }
}