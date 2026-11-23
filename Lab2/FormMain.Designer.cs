namespace HotelManagement
{
    partial class FormMain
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
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelTop = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panelDanhSachChucNang = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelTenKhachSan = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblTenNguoiDung = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.btnTrangChu = CreateMenuButton("btnTrangChu", "Trang chủ", Properties.Resources.MenuTrangChu, 6);
            this.btnSoDoPhong = CreateMenuButton("btnSoDoPhong", "Sơ đồ phòng", Properties.Resources.MenuSoDoPhong, 58);
            this.btnQuanLyPhong = CreateMenuButton("btnQuanLyPhong", "Phòng", Properties.Resources.MenuPhong, 110);
            this.button4 = CreateMenuButton("button4", "Loại phòng", Properties.Resources.MenuLoaiPhong, 162);
            this.button9 = CreateMenuButton("button9", "Danh sách đặt phòng", Properties.Resources.MenuDatPhong, 214);
            this.button10 = CreateMenuButton("button10", "Danh sách hóa đơn", Properties.Resources.MenuDanhSachHoaDon, 266);
            this.button11 = CreateMenuButton("button11", "Danh sách dịch vụ", Properties.Resources.MenuQuanLyDichVu, 318);
            this.button12 = CreateMenuButton("button12", "Danh sách tiện nghi", Properties.Resources.MenuTienNghi, 370);
            this.button6 = CreateMenuButton("button6", "Danh sách khách hàng", Properties.Resources.MenuQuanLyKhachHang, 422);
            this.button7 = CreateMenuButton("button7", "Danh sách nhân viên", Properties.Resources.MenuQuanLyNhanVien, 474);
            this.button5 = CreateMenuButton("button5", "Danh sách tài khoản", Properties.Resources.MenuQuanLyTaiKhoan, 526);
            this.button13 = CreateMenuButton("button13", "Thống kê", Properties.Resources.MenuThongKe, 578);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
            this.panelMenu.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
            this.panelDanhSachChucNang.SuspendLayout();
            this.SuspendLayout();
            //
            // panelMain - vùng nội dung (xanh honeydew theo mẫu)
            //
            this.panelMain.AutoScroll = true;
            this.panelMain.BackColor = System.Drawing.Color.Honeydew;
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(300, 68);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(900, 682);
            this.panelMain.TabIndex = 0;
            //
            // panelMenu - than bên trái chứa thông tin người dùng và menu chức năng
            //
            this.panelMenu.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panelMenu.Controls.Add(this.panelDanhSachChucNang);
            this.panelMenu.Controls.Add(this.panel4);
            this.panelMenu.Controls.Add(this.panelTop);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 68);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(300, 682);
            this.panelMenu.TabIndex = 1;
            //
            // panelTop - thông tin người dùng (SeaGreen nhạt hơn thanh tiêu đề)
            //
            this.panelTop.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panelTop.Controls.Add(this.pictureBox2);
            this.panelTop.Controls.Add(this.lblTenNguoiDung);
            this.panelTop.Controls.Add(this.linkLabel1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(300, 170);
            this.panelTop.TabIndex = 2;
            //
            // pictureBox2
            //
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = Properties.Resources.Avatar;
            this.pictureBox2.Location = new System.Drawing.Point(105, 26);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(90, 100);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            //
            // lblTenNguoiDung (FormMain.cs căn giữa theo panelTop.Width)
            //
            this.lblTenNguoiDung.AutoSize = true;
            this.lblTenNguoiDung.BackColor = System.Drawing.Color.Transparent;
            this.lblTenNguoiDung.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTenNguoiDung.ForeColor = System.Drawing.Color.White;
            this.lblTenNguoiDung.Location = new System.Drawing.Point(10, 135);
            this.lblTenNguoiDung.Name = "lblTenNguoiDung";
            this.lblTenNguoiDung.Size = new System.Drawing.Size(126, 23);
            this.lblTenNguoiDung.TabIndex = 2;
            this.lblTenNguoiDung.Text = "Người dùng";
            this.lblTenNguoiDung.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // linkLabel1
            //
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.BackColor = System.Drawing.Color.Transparent;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.linkLabel1.ForeColor = System.Drawing.Color.Firebrick;
            this.linkLabel1.LinkColor = System.Drawing.Color.Firebrick;
            this.linkLabel1.Location = new System.Drawing.Point(12, 8);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(65, 18);
            this.linkLabel1.TabIndex = 3;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Đăng xuất";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            //
            // panel4 - đường kẻ ngăn cách giữa thông tin người dùng và menu
            //
            this.panel4.BackColor = System.Drawing.Color.DarkCyan;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 170);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(300, 5);
            this.panel4.TabIndex = 4;
            //
            // panelDanhSachChucNang - các nút menu (có cuộn nếu màn hình nhỏ)
            //
            this.panelDanhSachChucNang.AutoScroll = true;
            this.panelDanhSachChucNang.BackColor = System.Drawing.Color.DarkCyan;
            this.panelDanhSachChucNang.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnTrangChu, this.btnSoDoPhong, this.btnQuanLyPhong, this.button4,
                this.button9, this.button10, this.button11, this.button12, this.button6,
                this.button7, this.button5, this.button13});
            this.panelDanhSachChucNang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDanhSachChucNang.Location = new System.Drawing.Point(0, 175);
            this.panelDanhSachChucNang.Name = "panelDanhSachChucNang";
            this.panelDanhSachChucNang.Size = new System.Drawing.Size(300, 507);
            this.panelDanhSachChucNang.TabIndex = 5;
            //
            // panel1 - thanh tiêu đề màu SeaGreen
            //
            this.panel1.BackColor = System.Drawing.Color.SeaGreen;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.labelTenKhachSan);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1200, 68);
            this.panel1.TabIndex = 6;
            //
            // pictureBox1
            //
            this.pictureBox1.BackColor = System.Drawing.Color.SeaGreen;
            this.pictureBox1.Image = Properties.Resources.HotelLogo;
            this.pictureBox1.Location = new System.Drawing.Point(14, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(48, 48);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            //
            // labelTenKhachSan
            //
            this.labelTenKhachSan.AutoSize = true;
            this.labelTenKhachSan.BackColor = System.Drawing.Color.Transparent;
            this.labelTenKhachSan.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.labelTenKhachSan.ForeColor = System.Drawing.Color.LightSalmon;
            this.labelTenKhachSan.Location = new System.Drawing.Point(70, 17);
            this.labelTenKhachSan.Name = "labelTenKhachSan";
            this.labelTenKhachSan.Size = new System.Drawing.Size(283, 37);
            this.labelTenKhachSan.TabIndex = 3;
            this.labelTenKhachSan.Text = "Hotel Management";
            //
            // FormMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hotel Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
            this.panelDanhSachChucNang.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button CreateMenuButton(string name, string text, System.Drawing.Image icon, int top)
        {
            return new System.Windows.Forms.Button
            {
                Name = name,
                Text = text,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Image = new System.Drawing.Bitmap(icon, new System.Drawing.Size(28, 28)),
                ImageAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new System.Windows.Forms.Padding(40, 0, 4, 0),
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = System.Drawing.Color.DarkCyan,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Microsoft Sans Serif", 11F),
                Location = new System.Drawing.Point(2, top),
                Size = new System.Drawing.Size(280, 50),
                UseVisualStyleBackColor = false,
                Cursor = System.Windows.Forms.Cursors.Hand
            };
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panelDanhSachChucNang;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelTenKhachSan;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblTenNguoiDung;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Button btnSoDoPhong;
        private System.Windows.Forms.Button btnQuanLyPhong;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button13;
    }
}
