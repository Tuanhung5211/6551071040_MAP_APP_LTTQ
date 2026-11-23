namespace HotelManagement.ChiTietTienNghi
{
    partial class FormDanhSachChiTietTienNghi
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dtgDanhSachTienNghiTheoLoaiPhong = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblChonLoaiPhong = new System.Windows.Forms.Label();
            this.cboLoaiPhong = new System.Windows.Forms.ComboBox();
            this.lblTenLoaiPhong = new System.Windows.Forms.Label();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgDanhSachTienNghiTheoLoaiPhong)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgDanhSachTienNghiTheoLoaiPhong
            // 
            this.dtgDanhSachTienNghiTheoLoaiPhong.AllowUserToAddRows = false;
            this.dtgDanhSachTienNghiTheoLoaiPhong.AllowUserToDeleteRows = false;
            this.dtgDanhSachTienNghiTheoLoaiPhong.AllowUserToResizeRows = false;
            this.dtgDanhSachTienNghiTheoLoaiPhong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgDanhSachTienNghiTheoLoaiPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgDanhSachTienNghiTheoLoaiPhong.Location = new System.Drawing.Point(12, 155);
            this.dtgDanhSachTienNghiTheoLoaiPhong.MultiSelect = false;
            this.dtgDanhSachTienNghiTheoLoaiPhong.Name = "dtgDanhSachTienNghiTheoLoaiPhong";
            this.dtgDanhSachTienNghiTheoLoaiPhong.ReadOnly = true;
            this.dtgDanhSachTienNghiTheoLoaiPhong.RowHeadersVisible = false;
            this.dtgDanhSachTienNghiTheoLoaiPhong.RowTemplate.Height = 40;
            this.dtgDanhSachTienNghiTheoLoaiPhong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgDanhSachTienNghiTheoLoaiPhong.Size = new System.Drawing.Size(776, 410);
            this.dtgDanhSachTienNghiTheoLoaiPhong.TabIndex = 0;
            this.dtgDanhSachTienNghiTheoLoaiPhong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgDanhSachTienNghiTheoLoaiPhong_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(152, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(496, 33);
            this.label1.TabIndex = 1;
            this.label1.Text = "DANH SÁCH TIỆN NGHI HIỆN CÓ";
            // 
            // lblChonLoaiPhong
            // 
            this.lblChonLoaiPhong.AutoSize = true;
            this.lblChonLoaiPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblChonLoaiPhong.Location = new System.Drawing.Point(60, 86);
            this.lblChonLoaiPhong.Name = "lblChonLoaiPhong";
            this.lblChonLoaiPhong.Size = new System.Drawing.Size(131, 25);
            this.lblChonLoaiPhong.TabIndex = 2;
            this.lblChonLoaiPhong.Text = "Chọn loại phòng:";
            this.lblChonLoaiPhong.Visible = false;
            // 
            // cboLoaiPhong
            // 
            this.cboLoaiPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cboLoaiPhong.FormattingEnabled = true;
            this.cboLoaiPhong.Location = new System.Drawing.Point(200, 82);
            this.cboLoaiPhong.Name = "cboLoaiPhong";
            this.cboLoaiPhong.Size = new System.Drawing.Size(250, 33);
            this.cboLoaiPhong.TabIndex = 3;
            this.cboLoaiPhong.Visible = false;
            this.cboLoaiPhong.SelectedIndexChanged += new System.EventHandler(this.cboLoaiPhong_SelectedIndexChanged);
            // 
            // lblTenLoaiPhong
            // 
            this.lblTenLoaiPhong.AutoSize = true;
            this.lblTenLoaiPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            this.lblTenLoaiPhong.ForeColor = System.Drawing.Color.Blue;
            this.lblTenLoaiPhong.Location = new System.Drawing.Point(306, 120);
            this.lblTenLoaiPhong.Name = "lblTenLoaiPhong";
            this.lblTenLoaiPhong.Size = new System.Drawing.Size(194, 29);
            this.lblTenLoaiPhong.TabIndex = 4;
            this.lblTenLoaiPhong.Text = "Tên loại phòng";
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.BackColor = System.Drawing.Color.Moccasin;
            this.btnCapNhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.btnCapNhat.Location = new System.Drawing.Point(227, 587);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(137, 59);
            this.btnCapNhat.TabIndex = 5;
            this.btnCapNhat.Text = "Thêm mới";
            this.btnCapNhat.UseVisualStyleBackColor = false;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            this.btnThoat.Location = new System.Drawing.Point(435, 587);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(137, 59);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // FormDanhSachChiTietTienNghi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 656);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.cboLoaiPhong);
            this.Controls.Add(this.lblChonLoaiPhong);
            this.Controls.Add(this.lblTenLoaiPhong);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtgDanhSachTienNghiTheoLoaiPhong);
            this.Name = "FormDanhSachChiTietTienNghi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý các tiện nghi theo loại phòng";
            this.Load += new System.EventHandler(this.FormDanhSachChiTietTienNghi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgDanhSachTienNghiTheoLoaiPhong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dtgDanhSachTienNghiTheoLoaiPhong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblChonLoaiPhong;
        private System.Windows.Forms.ComboBox cboLoaiPhong;
        private System.Windows.Forms.Label lblTenLoaiPhong;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnThoat;
    }
}
