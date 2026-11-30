namespace HotelManagement.PhieuThue
{
    partial class FormSuaChiTietPhieuThue
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbMaCTDP = new System.Windows.Forms.Label();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.cbTrangThaiCTDP = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelSoNguoi = new System.Windows.Forms.Label();
            this.txtSoNguoi = new System.Windows.Forms.TextBox();
            this.labelDonGia = new System.Windows.Forms.Label();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.labelCheckIn = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.labelCheckOut = new System.Windows.Forms.Label();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            //
            // panel1
            //
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.labelSoNguoi);
            this.panel1.Controls.Add(this.txtSoNguoi);
            this.panel1.Controls.Add(this.labelDonGia);
            this.panel1.Controls.Add(this.txtDonGia);
            this.panel1.Controls.Add(this.labelCheckIn);
            this.panel1.Controls.Add(this.dtpCheckIn);
            this.panel1.Controls.Add(this.labelCheckOut);
            this.panel1.Controls.Add(this.dtpCheckOut);
            this.panel1.Location = new System.Drawing.Point(40, 170);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(880, 160);
            this.panel1.TabIndex = 22;
            //
            // labelSoNguoi
            //
            this.labelSoNguoi.AutoSize = true;
            this.labelSoNguoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.labelSoNguoi.Location = new System.Drawing.Point(20, 20);
            this.labelSoNguoi.Name = "labelSoNguoi";
            this.labelSoNguoi.Size = new System.Drawing.Size(87, 26);
            this.labelSoNguoi.TabIndex = 0;
            this.labelSoNguoi.Text = "Số người";
            //
            // txtSoNguoi
            //
            this.txtSoNguoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.txtSoNguoi.Location = new System.Drawing.Point(130, 15);
            this.txtSoNguoi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSoNguoi.Name = "txtSoNguoi";
            this.txtSoNguoi.Size = new System.Drawing.Size(120, 32);
            this.txtSoNguoi.TabIndex = 1;
            //
            // labelDonGia
            //
            this.labelDonGia.AutoSize = true;
            this.labelDonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.labelDonGia.Location = new System.Drawing.Point(330, 20);
            this.labelDonGia.Name = "labelDonGia";
            this.labelDonGia.Size = new System.Drawing.Size(87, 26);
            this.labelDonGia.TabIndex = 2;
            this.labelDonGia.Text = "Đơn giá";
            //
            // txtDonGia
            //
            this.txtDonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.txtDonGia.Location = new System.Drawing.Point(430, 15);
            this.txtDonGia.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(200, 32);
            this.txtDonGia.TabIndex = 3;
            //
            // labelCheckIn
            //
            this.labelCheckIn.AutoSize = true;
            this.labelCheckIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.labelCheckIn.Location = new System.Drawing.Point(20, 90);
            this.labelCheckIn.Name = "labelCheckIn";
            this.labelCheckIn.Size = new System.Drawing.Size(83, 26);
            this.labelCheckIn.TabIndex = 4;
            this.labelCheckIn.Text = "Check-in";
            //
            // dtpCheckIn
            //
            this.dtpCheckIn.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpCheckIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckIn.Location = new System.Drawing.Point(130, 85);
            this.dtpCheckIn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(230, 32);
            this.dtpCheckIn.TabIndex = 5;
            //
            // labelCheckOut
            //
            this.labelCheckOut.AutoSize = true;
            this.labelCheckOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.labelCheckOut.Location = new System.Drawing.Point(420, 90);
            this.labelCheckOut.Name = "labelCheckOut";
            this.labelCheckOut.Size = new System.Drawing.Size(94, 26);
            this.labelCheckOut.TabIndex = 6;
            this.labelCheckOut.Text = "Check-out";
            //
            // dtpCheckOut
            //
            this.dtpCheckOut.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpCheckOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckOut.Location = new System.Drawing.Point(530, 85);
            this.dtpCheckOut.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(230, 32);
            this.dtpCheckOut.TabIndex = 7;
            //
            // lbMaCTDP
            //
            this.lbMaCTDP.AutoSize = true;
            this.lbMaCTDP.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            this.lbMaCTDP.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
            this.lbMaCTDP.Location = new System.Drawing.Point(145, 30);
            this.lbMaCTDP.Name = "lbMaCTDP";
            this.lbMaCTDP.Size = new System.Drawing.Size(718, 31);
            this.lbMaCTDP.TabIndex = 19;
            this.lbMaCTDP.Text = "Cập nhật chi tiết phiếu thuê {mã CT phiếu thuê}";
            //
            // btnThoat
            //
            this.btnThoat.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.btnThoat.Location = new System.Drawing.Point(512, 360);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(137, 59);
            this.btnThoat.TabIndex = 18;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // btnCapNhat
            //
            this.btnCapNhat.BackColor = System.Drawing.Color.Moccasin;
            this.btnCapNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.btnCapNhat.Location = new System.Drawing.Point(301, 360);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(137, 59);
            this.btnCapNhat.TabIndex = 17;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = false;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            //
            // cbTrangThaiCTDP
            //
            this.cbTrangThaiCTDP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.cbTrangThaiCTDP.FormattingEnabled = true;
            this.cbTrangThaiCTDP.Items.AddRange(new object[]
            {
                "Đã đặt",
                "Đang thuê",
                "Đã thanh toán"
            });
            this.cbTrangThaiCTDP.Location = new System.Drawing.Point(411, 116);
            this.cbTrangThaiCTDP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbTrangThaiCTDP.Name = "cbTrangThaiCTDP";
            this.cbTrangThaiCTDP.Size = new System.Drawing.Size(275, 33);
            this.cbTrangThaiCTDP.TabIndex = 21;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.label1.Location = new System.Drawing.Point(281, 125);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 26);
            this.label1.TabIndex = 20;
            this.label1.Text = "Trạng thái";
            //
            // FormSuaChiTietPhieuThue
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(959, 440);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cbTrangThaiCTDP);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbMaCTDP);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnCapNhat);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormSuaChiTietPhieuThue";
            this.Text = "Cập nhật chi tiết phiếu thuê";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbMaCTDP;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.ComboBox cbTrangThaiCTDP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelSoNguoi;
        private System.Windows.Forms.TextBox txtSoNguoi;
        private System.Windows.Forms.Label labelDonGia;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label labelCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label labelCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
    }
}
