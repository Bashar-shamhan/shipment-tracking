namespace ShipmentTracking.PL
{
    partial class FormViewShipments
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
            this.dataGridViewShipments = new System.Windows.Forms.DataGridView();
            this.btnLoadShipments = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnUpdateLocation = new System.Windows.Forms.Button();
            this.txtTrackingNumber = new System.Windows.Forms.TextBox();
            this.txtNewLocation = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewShipments)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewShipments
            // 
            this.dataGridViewShipments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewShipments.Location = new System.Drawing.Point(49, 88);
            this.dataGridViewShipments.Name = "dataGridViewShipments";
            this.dataGridViewShipments.Size = new System.Drawing.Size(631, 290);
            this.dataGridViewShipments.TabIndex = 0;
            this.dataGridViewShipments.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewShipments_CellContentClick);
            // 
            // btnLoadShipments
            // 
            this.btnLoadShipments.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnLoadShipments.Font = new System.Drawing.Font("Tahoma", 13F);
            this.btnLoadShipments.Location = new System.Drawing.Point(307, 444);
            this.btnLoadShipments.Name = "btnLoadShipments";
            this.btnLoadShipments.Size = new System.Drawing.Size(153, 39);
            this.btnLoadShipments.TabIndex = 1;
            this.btnLoadShipments.Text = "تحميل الشحنات";
            this.btnLoadShipments.UseVisualStyleBackColor = false;
            this.btnLoadShipments.Click += new System.EventHandler(this.btnLoadShipments_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label1.Location = new System.Drawing.Point(1018, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "رقم التتبع";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Tahoma", 13F);
            this.label2.Location = new System.Drawing.Point(1018, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "الموقع الجديد";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnUpdateLocation
            // 
            this.btnUpdateLocation.Font = new System.Drawing.Font("Tahoma", 13F);
            this.btnUpdateLocation.Location = new System.Drawing.Point(858, 444);
            this.btnUpdateLocation.Name = "btnUpdateLocation";
            this.btnUpdateLocation.Size = new System.Drawing.Size(131, 39);
            this.btnUpdateLocation.TabIndex = 4;
            this.btnUpdateLocation.Text = "تحديث الموقع";
            this.btnUpdateLocation.UseVisualStyleBackColor = true;
            this.btnUpdateLocation.Click += new System.EventHandler(this.btnUpdateLocation_Click);
            // 
            // txtTrackingNumber
            // 
            this.txtTrackingNumber.Location = new System.Drawing.Point(802, 124);
            this.txtTrackingNumber.Name = "txtTrackingNumber";
            this.txtTrackingNumber.Size = new System.Drawing.Size(187, 20);
            this.txtTrackingNumber.TabIndex = 5;
            this.txtTrackingNumber.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtNewLocation
            // 
            this.txtNewLocation.Location = new System.Drawing.Point(802, 230);
            this.txtNewLocation.Name = "txtNewLocation";
            this.txtNewLocation.Size = new System.Drawing.Size(187, 20);
            this.txtNewLocation.TabIndex = 6;
            this.txtNewLocation.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // FormViewShipments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(1167, 531);
            this.Controls.Add(this.txtNewLocation);
            this.Controls.Add(this.txtTrackingNumber);
            this.Controls.Add(this.btnUpdateLocation);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLoadShipments);
            this.Controls.Add(this.dataGridViewShipments);
            this.Name = "FormViewShipments";
            this.Text = "FormViewShipments";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewShipments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewShipments;
        private System.Windows.Forms.Button btnLoadShipments;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnUpdateLocation;
        private System.Windows.Forms.TextBox txtTrackingNumber;
        private System.Windows.Forms.TextBox txtNewLocation;
    }
}