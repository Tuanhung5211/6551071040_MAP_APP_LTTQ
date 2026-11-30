namespace HotelManagement.PhieuThue
{
    partial class FormDanhSachDichVuPhongDaDung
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
            this.LabelThemTienNghi = new System.Windows.Forms.Label();
            this.lbSoPhong = new System.Windows.Forms.Label();
            this.lbSoCTPhieu = new System.Windows.Forms.Label();
            this.dtgDanhSachDichVu = new System.Windows.Forms.DataGridView();
            this.btnThemDV = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgDanhSachDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            //
            // LabelThemTienNghi
            //
            this.LabelThemTienNghi.AutoSize = true;
            this.LabelThemTienNghi.Font = new System.Drawing.Font("Segoe UI", 20.25F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelThemTienNghi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))),
                ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.LabelThemTienNghi.Location = new System.Drawing.Point(214, 11);
            this.LabelThemTienNghi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelThemTienNghi.Name = "LabelThemTienNghi";
            this.LabelThemTienNghi.Size = new System.Drawing.Size(448, 46);
            this.LabelThemTienNghi.TabIndex = 19;
            this.LabelThemTienNghi.Text = "Danh sách dịch vụ đã dùng";
            //
            // lbSoPhong
            //
            this.lbSoPhong.AutoSize = true;
            this.lbSoPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSoPhong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))),
                ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lbSoPhong.Location = new System.Drawing.Point(82, 101);
            this.lbSoPhong.Name = "lbSoPhong";
            this.lbSoPhong.Size = new System.Drawing.Size(76, 26);
            this.lbSoPhong.TabIndex = 22;
            this.lbSoPhong.Text = "Số phòng:";
            //
            // lbSoCTPhieu
            //
            this.lbSoCTPhieu.AutoSize = true;
            this.lbSoCTPhieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSoCTPhieu.ForeColor = System.Drawing.Color.Green;
            this.lbSoCTPhieu.Location = new System.Drawing.Point(483, 101);
            this.lbSoCTPhieu.Name = "lbSoCTPhieu";
            this.lbSoCTPhieu.Size = new System.Drawing.Size(76, 26);
            this.lbSoCTPhieu.TabIndex = 23;
            this.lbSoCTPhieu.Text = "Mã chi tiết phiếu:";
            //
            // dtgDanhSachDichVu
            //
            this.dtgDanhSachDichVu.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgDanhSachDichVu.Location = new System.Drawing.Point(12, 166);
            this.dtgDanhSachDichVu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtgDanhSachDichVu.Name = "dtgDanhSachDichVu";
            this.dtgDanhSachDichVu.RowHeadersWidth = 51;
            this.dtgDanhSachDichVu.RowTemplate.Height = 24;
            this.dtgDanhSachDichVu.Size = new System.Drawing.Size(859, 391);
            this.dtgDanhSachDichVu.TabIndex = 24;
            this.dtgDanhSachDichVu.CellContentClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dtgDanhSachDichVu_CellContentClick);
            //
            // btnThemDV
            //
            this.btnThemDV.BackColor = System.Drawing.Color.Orchid;
            this.btnThemDV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemDV.Location = new System.Drawing.Point(180, 584);
            this.btnThemDV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThemDV.Name = "btnThemDV";
            this.btnThemDV.Size = new System.Drawing.Size(193, 59);
            this.btnThemDV.TabIndex = 25;
            this.btnThemDV.Text = "Thêm dịch vụ";
            this.btnThemDV.UseVisualStyleBackColor = false;
            this.btnThemDV.Click += new System.EventHandler(this.btnThemDV_Click);
            //
            // btnThoat
            //
            this.btnThoat.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.Location = new System.Drawing.Point(434, 584);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(137, 59);
            this.btnThoat.TabIndex = 26;
            this.btnThoat.Text = "OK";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            //
            // pictureBox1
            //
            this.pictureBox1.Image = global::HotelManagement.Properties.Resources.Phong;
            this.pictureBox1.Location = new System.Drawing.Point(12, 84);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 59);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            //
            // pictureBox2
            //
            this.pictureBox2.Image = global::HotelManagement.Properties.Resources.details;
            this.pictureBox2.Location = new System.Drawing.Point(434, 84);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(43, 59);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 21;
            this.pictureBox2.TabStop = false;
            //
            // txtTimKiem
            //
            this.txtTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F,
                System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiem.Location = new System.Drawing.Point(600, 24);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(180, 32);
            this.txtTimKiem.TabIndex = 27;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            //
            // pictureBox3
            //
            this.pictureBox3.Image = global::HotelManagement.Properties.Resources.search;
            this.pictureBox3.Location = new System.Drawing.Point(558, 19);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(39, 37);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 28;
            this.pictureBox3.TabStop = false;
            //
            // btnXuatExcel
            //
            this.btnXuatExcel.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnXuatExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F,
                System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuatExcel.Location = new System.Drawing.Point(620, 584);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(180, 59);
            this.btnXuatExcel.TabIndex = 29;
            this.btnXuatExcel.Text = "Xuất file Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            //
            // FormDanhSachDichVuPhongDaDung
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(883, 658);
            this.Controls.Add(this.btnXuatExcel);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnThemDV);
            this.Controls.Add(this.dtgDanhSachDichVu);
            this.Controls.Add(this.lbSoCTPhieu);
            this.Controls.Add(this.lbSoPhong);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LabelThemTienNghi);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormDanhSachDichVuPhongDaDung";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý dịch vụ đã dùng theo phòng";
            ((System.ComponentModel.ISupportInitialize)(this.dtgDanhSachDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label LabelThemTienNghi;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbSoPhong;
        private System.Windows.Forms.Label lbSoCTPhieu;
        private System.Windows.Forms.DataGridView dtgDanhSachDichVu;
        private System.Windows.Forms.Button btnThemDV;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button btnXuatExcel;
    }
}
