namespace HotelManagement.PhieuThue
{
    partial class FormThemDichVuPhongDaDung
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
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnThemDV = new System.Windows.Forms.Button();
            this.lbSoCTPhieu = new System.Windows.Forms.Label();
            this.lbSoPhong = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LabelThemTienNghi = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaDV = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbTenDV = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lbThanhTien = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            //
            // panel1
            //
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Location = new System.Drawing.Point(13, 168);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(862, 361);
            this.panel1.TabIndex = 44;
            //
            // btnThoat
            //
            this.btnThoat.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.btnThoat.Location = new System.Drawing.Point(492, 548);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(137, 59);
            this.btnThoat.TabIndex = 34;
            this.btnThoat.Text = "OK";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // btnThemDV
            //
            this.btnThemDV.BackColor = System.Drawing.Color.Orchid;
            this.btnThemDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.btnThemDV.Location = new System.Drawing.Point(238, 548);
            this.btnThemDV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThemDV.Name = "btnThemDV";
            this.btnThemDV.Size = new System.Drawing.Size(193, 59);
            this.btnThemDV.TabIndex = 33;
            this.btnThemDV.Text = "Thêm dịch vụ";
            this.btnThemDV.UseVisualStyleBackColor = false;
            this.btnThemDV.Click += new System.EventHandler(this.btnThemDV_Click);
            //
            // lbSoCTPhieu
            //
            this.lbSoCTPhieu.AutoSize = true;
            this.lbSoCTPhieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            this.lbSoCTPhieu.ForeColor = System.Drawing.Color.Green;
            this.lbSoCTPhieu.Location = new System.Drawing.Point(487, 101);
            this.lbSoCTPhieu.Name = "lbSoCTPhieu";
            this.lbSoCTPhieu.Size = new System.Drawing.Size(76, 26);
            this.lbSoCTPhieu.TabIndex = 31;
            this.lbSoCTPhieu.Text = "label2";
            //
            // lbSoPhong
            //
            this.lbSoPhong.AutoSize = true;
            this.lbSoPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            this.lbSoPhong.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
            this.lbSoPhong.Location = new System.Drawing.Point(86, 101);
            this.lbSoPhong.Name = "lbSoPhong";
            this.lbSoPhong.Size = new System.Drawing.Size(76, 26);
            this.lbSoPhong.TabIndex = 30;
            this.lbSoPhong.Text = "label1";
            //
            // pictureBox2
            //
            // Tài liệu dùng Properties.Resources.PhieuThue, nhưng resource này không tồn tại
            // trong project; dùng icon DichVu có sẵn thay thế.
            this.pictureBox2.Image = Properties.Resources.DichVu;
            this.pictureBox2.Location = new System.Drawing.Point(438, 84);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(43, 59);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 29;
            this.pictureBox2.TabStop = false;
            //
            // pictureBox1
            //
            this.pictureBox1.Image = Properties.Resources.Phong;
            this.pictureBox1.Location = new System.Drawing.Point(16, 84);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 59);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 28;
            this.pictureBox1.TabStop = false;
            //
            // LabelThemTienNghi
            //
            this.LabelThemTienNghi.AutoSize = true;
            this.LabelThemTienNghi.Font = new System.Drawing.Font("Segoe UI", 20.25F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            this.LabelThemTienNghi.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
            this.LabelThemTienNghi.Location = new System.Drawing.Point(218, 11);
            this.LabelThemTienNghi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelThemTienNghi.Name = "LabelThemTienNghi";
            this.LabelThemTienNghi.Size = new System.Drawing.Size(346, 46);
            this.LabelThemTienNghi.TabIndex = 27;
            this.LabelThemTienNghi.Text = "Thêm dịch vụ phòng";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.label1.Location = new System.Drawing.Point(107, 195);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 26);
            this.label1.TabIndex = 35;
            this.label1.Text = "Mã dịch vụ";
            //
            // txtMaDV
            //
            this.txtMaDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.txtMaDV.Location = new System.Drawing.Point(230, 191);
            this.txtMaDV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMaDV.Name = "txtMaDV";
            this.txtMaDV.ReadOnly = true;
            this.txtMaDV.Size = new System.Drawing.Size(147, 32);
            this.txtMaDV.TabIndex = 36;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.label2.Location = new System.Drawing.Point(447, 199);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 26);
            this.label2.TabIndex = 37;
            this.label2.Text = "Tên dịch vụ";
            //
            // cbTenDV
            //
            this.cbTenDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.cbTenDV.FormattingEnabled = true;
            this.cbTenDV.Location = new System.Drawing.Point(577, 196);
            this.cbTenDV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbTenDV.Name = "cbTenDV";
            this.cbTenDV.Size = new System.Drawing.Size(220, 34);
            this.cbTenDV.TabIndex = 38;
            this.cbTenDV.SelectedIndexChanged += new System.EventHandler(this.cbTenDV_SelectedIndexChanged);
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.label3.Location = new System.Drawing.Point(126, 309);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 26);
            this.label3.TabIndex = 39;
            this.label3.Text = "Số lượng";
            //
            // txtSoLuong
            //
            this.txtSoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.txtSoLuong.Location = new System.Drawing.Point(230, 309);
            this.txtSoLuong.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(147, 32);
            this.txtSoLuong.TabIndex = 40;
            this.txtSoLuong.TextChanged += new System.EventHandler(this.txtSoLuong_TextChanged);
            //
            // txtDonGia
            //
            this.txtDonGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.txtDonGia.Location = new System.Drawing.Point(577, 309);
            this.txtDonGia.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.ReadOnly = true;
            this.txtDonGia.Size = new System.Drawing.Size(220, 32);
            this.txtDonGia.TabIndex = 42;
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.label4.Location = new System.Drawing.Point(476, 316);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 26);
            this.label4.TabIndex = 41;
            this.label4.Text = "Đơn giá";
            //
            // lbThanhTien
            //
            this.lbThanhTien.AutoSize = true;
            this.lbThanhTien.Font = new System.Drawing.Font("Segoe UI", 20.25F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            this.lbThanhTien.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
            this.lbThanhTien.Location = new System.Drawing.Point(269, 432);
            this.lbThanhTien.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbThanhTien.Name = "lbThanhTien";
            this.lbThanhTien.Size = new System.Drawing.Size(208, 46);
            this.lbThanhTien.TabIndex = 43;
            this.lbThanhTien.Text = "Thành tiền: ";
            //
            // FormThemDichVuPhongDaDung
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(887, 621);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lbThanhTien);
            this.Controls.Add(this.txtDonGia);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtSoLuong);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbTenDV);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtMaDV);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnThemDV);
            this.Controls.Add(this.lbSoCTPhieu);
            this.Controls.Add(this.lbSoPhong);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LabelThemTienNghi);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormThemDichVuPhongDaDung";
            this.Text = "Thêm dịch vụ đã dùng theo phòng";
            this.Load += new System.EventHandler(this.FormThemDichVuPhongDaDung_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnThemDV;
        private System.Windows.Forms.Label lbSoCTPhieu;
        private System.Windows.Forms.Label lbSoPhong;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LabelThemTienNghi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaDV;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbTenDV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbThanhTien;
        private System.Windows.Forms.Panel panel1;
    }
}
