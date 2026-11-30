namespace HotelManagement.BaoCao
{
    partial class FormBaoCaoThongKe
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
            this.tblRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnXemThongKe = new System.Windows.Forms.Button();
            this.pnlCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardPhong = new System.Windows.Forms.Panel();
            this.lblCardPhong = new System.Windows.Forms.Label();
            this.lblDoanhThuPhong = new System.Windows.Forms.Label();
            this.cardDichVu = new System.Windows.Forms.Panel();
            this.lblCardDichVu = new System.Windows.Forms.Label();
            this.lblDoanhThuDichVu = new System.Windows.Forms.Label();
            this.cardSoPhong = new System.Windows.Forms.Panel();
            this.lblCardSoPhong = new System.Windows.Forms.Label();
            this.lblSoPhongDat = new System.Windows.Forms.Label();
            this.pnlNoiDung = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTrai = new System.Windows.Forms.TableLayoutPanel();
            this.lblTopLoaiPhongDoanhThu = new System.Windows.Forms.Label();
            this.lblTopLoaiPhongDat = new System.Windows.Forms.Label();
            this.lblTopDichVu = new System.Windows.Forms.Label();
            this.lblBieuDoTronTieuDe = new System.Windows.Forms.Label();
            this.pnlBieuDoTron = new System.Windows.Forms.Panel();
            this.pnlPhai = new System.Windows.Forms.TableLayoutPanel();
            this.lblBarDoanhThuTieuDe = new System.Windows.Forms.Label();
            this.pnlBarDoanhThu = new System.Windows.Forms.Panel();
            this.lblBarSoPhongTieuDe = new System.Windows.Forms.Label();
            this.pnlBarSoPhong = new System.Windows.Forms.Panel();
            this.tblRoot.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.cardPhong.SuspendLayout();
            this.cardDichVu.SuspendLayout();
            this.cardSoPhong.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.pnlTrai.SuspendLayout();
            this.pnlPhai.SuspendLayout();
            this.SuspendLayout();
            //
            // tblRoot
            //
            this.tblRoot.ColumnCount = 1;
            this.tblRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblRoot.Controls.Add(this.pnlFilter, 0, 0);
            this.tblRoot.Controls.Add(this.pnlCards, 0, 1);
            this.tblRoot.Controls.Add(this.pnlNoiDung, 0, 2);
            this.tblRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblRoot.Location = new System.Drawing.Point(0, 0);
            this.tblRoot.Name = "tblRoot";
            this.tblRoot.RowCount = 3;
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tblRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblRoot.TabIndex = 0;
            //
            // pnlFilter
            //
            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(232, 240, 254);
            this.pnlFilter.Controls.Add(this.lblTitle);
            this.pnlFilter.Controls.Add(this.lblTuNgay);
            this.pnlFilter.Controls.Add(this.dtpTuNgay);
            this.pnlFilter.Controls.Add(this.lblDenNgay);
            this.pnlFilter.Controls.Add(this.dtpDenNgay);
            this.pnlFilter.Controls.Add(this.btnXemThongKe);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlFilter.Margin = new System.Windows.Forms.Padding(3);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(880, 54);
            this.pnlFilter.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblTitle.Location = new System.Drawing.Point(14, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 27);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BÁO CÁO THỐNG KÊ KINH DOANH";
            //
            // lblTuNgay
            //
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(360, 19);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(52, 16);
            this.lblTuNgay.TabIndex = 1;
            this.lblTuNgay.Text = "Từ ngày";
            //
            // dtpTuNgay
            //
            this.dtpTuNgay.Location = new System.Drawing.Point(416, 15);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 22);
            this.dtpTuNgay.TabIndex = 2;
            //
            // lblDenNgay
            //
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(556, 19);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(56, 16);
            this.lblDenNgay.TabIndex = 3;
            this.lblDenNgay.Text = "Đến ngày";
            //
            // dtpDenNgay
            //
            this.dtpDenNgay.Location = new System.Drawing.Point(616, 15);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 22);
            this.dtpDenNgay.TabIndex = 4;
            //
            // btnXemThongKe
            //
            this.btnXemThongKe.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnXemThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemThongKe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemThongKe.ForeColor = System.Drawing.Color.White;
            this.btnXemThongKe.Location = new System.Drawing.Point(760, 12);
            this.btnXemThongKe.Name = "btnXemThongKe";
            this.btnXemThongKe.Size = new System.Drawing.Size(106, 30);
            this.btnXemThongKe.TabIndex = 5;
            this.btnXemThongKe.Text = "Xem thống kê";
            this.btnXemThongKe.UseVisualStyleBackColor = false;
            this.btnXemThongKe.Click += new System.EventHandler(this.btnXemThongKe_Click);
            //
            // pnlCards
            //
            this.pnlCards.ColumnCount = 3;
            this.pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.pnlCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.334F));
            this.pnlCards.Controls.Add(this.cardPhong, 0, 0);
            this.pnlCards.Controls.Add(this.cardDichVu, 1, 0);
            this.pnlCards.Controls.Add(this.cardSoPhong, 2, 0);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCards.Location = new System.Drawing.Point(3, 66);
            this.pnlCards.Margin = new System.Windows.Forms.Padding(3);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.RowCount = 1;
            this.pnlCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlCards.Size = new System.Drawing.Size(880, 86);
            this.pnlCards.TabIndex = 1;
            //
            // cardPhong
            //
            this.cardPhong.BackColor = System.Drawing.Color.FromArgb(246, 138, 138);
            this.cardPhong.Controls.Add(this.lblCardPhong);
            this.cardPhong.Controls.Add(this.lblDoanhThuPhong);
            this.cardPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPhong.Location = new System.Drawing.Point(3, 3);
            this.cardPhong.Margin = new System.Windows.Forms.Padding(6);
            this.cardPhong.Name = "cardPhong";
            this.cardPhong.Size = new System.Drawing.Size(282, 80);
            this.cardPhong.TabIndex = 0;
            //
            // lblCardPhong
            //
            this.lblCardPhong.AutoSize = true;
            this.lblCardPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardPhong.ForeColor = System.Drawing.Color.White;
            this.lblCardPhong.Location = new System.Drawing.Point(12, 10);
            this.lblCardPhong.Name = "lblCardPhong";
            this.lblCardPhong.Size = new System.Drawing.Size(160, 17);
            this.lblCardPhong.TabIndex = 0;
            this.lblCardPhong.Text = "Doanh thu thuê phòng";
            //
            // lblDoanhThuPhong
            //
            this.lblDoanhThuPhong.AutoSize = true;
            this.lblDoanhThuPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThuPhong.ForeColor = System.Drawing.Color.White;
            this.lblDoanhThuPhong.Location = new System.Drawing.Point(12, 40);
            this.lblDoanhThuPhong.Name = "lblDoanhThuPhong";
            this.lblDoanhThuPhong.Size = new System.Drawing.Size(100, 28);
            this.lblDoanhThuPhong.TabIndex = 1;
            this.lblDoanhThuPhong.Text = "0 VNĐ";
            //
            // cardDichVu
            //
            this.cardDichVu.BackColor = System.Drawing.Color.FromArgb(196, 178, 90);
            this.cardDichVu.Controls.Add(this.lblCardDichVu);
            this.cardDichVu.Controls.Add(this.lblDoanhThuDichVu);
            this.cardDichVu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDichVu.Location = new System.Drawing.Point(297, 3);
            this.cardDichVu.Margin = new System.Windows.Forms.Padding(6);
            this.cardDichVu.Name = "cardDichVu";
            this.cardDichVu.Size = new System.Drawing.Size(282, 80);
            this.cardDichVu.TabIndex = 1;
            //
            // lblCardDichVu
            //
            this.lblCardDichVu.AutoSize = true;
            this.lblCardDichVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardDichVu.ForeColor = System.Drawing.Color.White;
            this.lblCardDichVu.Location = new System.Drawing.Point(12, 10);
            this.lblCardDichVu.Name = "lblCardDichVu";
            this.lblCardDichVu.Size = new System.Drawing.Size(150, 17);
            this.lblCardDichVu.TabIndex = 0;
            this.lblCardDichVu.Text = "Doanh thu dịch vụ";
            //
            // lblDoanhThuDichVu
            //
            this.lblDoanhThuDichVu.AutoSize = true;
            this.lblDoanhThuDichVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThuDichVu.ForeColor = System.Drawing.Color.White;
            this.lblDoanhThuDichVu.Location = new System.Drawing.Point(12, 40);
            this.lblDoanhThuDichVu.Name = "lblDoanhThuDichVu";
            this.lblDoanhThuDichVu.Size = new System.Drawing.Size(100, 28);
            this.lblDoanhThuDichVu.TabIndex = 1;
            this.lblDoanhThuDichVu.Text = "0 VNĐ";
            //
            // cardSoPhong
            //
            this.cardSoPhong.BackColor = System.Drawing.Color.FromArgb(120, 178, 138);
            this.cardSoPhong.Controls.Add(this.lblCardSoPhong);
            this.cardSoPhong.Controls.Add(this.lblSoPhongDat);
            this.cardSoPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSoPhong.Location = new System.Drawing.Point(591, 3);
            this.cardSoPhong.Margin = new System.Windows.Forms.Padding(6);
            this.cardSoPhong.Name = "cardSoPhong";
            this.cardSoPhong.Size = new System.Drawing.Size(282, 80);
            this.cardSoPhong.TabIndex = 2;
            //
            // lblCardSoPhong
            //
            this.lblCardSoPhong.AutoSize = true;
            this.lblCardSoPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardSoPhong.ForeColor = System.Drawing.Color.White;
            this.lblCardSoPhong.Location = new System.Drawing.Point(12, 10);
            this.lblCardSoPhong.Name = "lblCardSoPhong";
            this.lblCardSoPhong.Size = new System.Drawing.Size(100, 17);
            this.lblCardSoPhong.TabIndex = 0;
            this.lblCardSoPhong.Text = "Số phòng đặt";
            //
            // lblSoPhongDat
            //
            this.lblSoPhongDat.AutoSize = true;
            this.lblSoPhongDat.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.lblSoPhongDat.ForeColor = System.Drawing.Color.White;
            this.lblSoPhongDat.Location = new System.Drawing.Point(12, 40);
            this.lblSoPhongDat.Name = "lblSoPhongDat";
            this.lblSoPhongDat.Size = new System.Drawing.Size(40, 28);
            this.lblSoPhongDat.TabIndex = 1;
            this.lblSoPhongDat.Text = "0";
            //
            // pnlNoiDung
            //
            this.pnlNoiDung.ColumnCount = 2;
            this.pnlNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.pnlNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.pnlNoiDung.Controls.Add(this.pnlTrai, 0, 0);
            this.pnlNoiDung.Controls.Add(this.pnlPhai, 1, 0);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(3, 158);
            this.pnlNoiDung.Margin = new System.Windows.Forms.Padding(3);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.RowCount = 1;
            this.pnlNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlNoiDung.Size = new System.Drawing.Size(880, 513);
            this.pnlNoiDung.TabIndex = 2;
            //
            // pnlTrai
            //
            this.pnlTrai.BackColor = System.Drawing.Color.FromArgb(232, 216, 236);
            this.pnlTrai.ColumnCount = 1;
            this.pnlTrai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlTrai.Controls.Add(this.lblTopLoaiPhongDoanhThu, 0, 0);
            this.pnlTrai.Controls.Add(this.lblTopLoaiPhongDat, 0, 1);
            this.pnlTrai.Controls.Add(this.lblTopDichVu, 0, 2);
            this.pnlTrai.Controls.Add(this.lblBieuDoTronTieuDe, 0, 3);
            this.pnlTrai.Controls.Add(this.pnlBieuDoTron, 0, 4);
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrai.Location = new System.Drawing.Point(3, 3);
            this.pnlTrai.Margin = new System.Windows.Forms.Padding(6);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.RowCount = 5;
            this.pnlTrai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.pnlTrai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.pnlTrai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.pnlTrai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.pnlTrai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlTrai.Size = new System.Drawing.Size(327, 507);
            this.pnlTrai.TabIndex = 0;
            //
            // lblTopLoaiPhongDoanhThu
            //
            this.lblTopLoaiPhongDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTopLoaiPhongDoanhThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblTopLoaiPhongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(128, 0, 128);
            this.lblTopLoaiPhongDoanhThu.Location = new System.Drawing.Point(3, 3);
            this.lblTopLoaiPhongDoanhThu.Name = "lblTopLoaiPhongDoanhThu";
            this.lblTopLoaiPhongDoanhThu.Size = new System.Drawing.Size(321, 32);
            this.lblTopLoaiPhongDoanhThu.TabIndex = 0;
            this.lblTopLoaiPhongDoanhThu.Text = "Loại phòng doanh thu cao nhất";
            this.lblTopLoaiPhongDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTopLoaiPhongDat
            //
            this.lblTopLoaiPhongDat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTopLoaiPhongDat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblTopLoaiPhongDat.ForeColor = System.Drawing.Color.FromArgb(128, 0, 128);
            this.lblTopLoaiPhongDat.Location = new System.Drawing.Point(3, 41);
            this.lblTopLoaiPhongDat.Name = "lblTopLoaiPhongDat";
            this.lblTopLoaiPhongDat.Size = new System.Drawing.Size(321, 32);
            this.lblTopLoaiPhongDat.TabIndex = 1;
            this.lblTopLoaiPhongDat.Text = "Loại phòng được đặt nhiều nhất";
            this.lblTopLoaiPhongDat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTopDichVu
            //
            this.lblTopDichVu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTopDichVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblTopDichVu.ForeColor = System.Drawing.Color.FromArgb(128, 0, 128);
            this.lblTopDichVu.Location = new System.Drawing.Point(3, 79);
            this.lblTopDichVu.Name = "lblTopDichVu";
            this.lblTopDichVu.Size = new System.Drawing.Size(321, 32);
            this.lblTopDichVu.TabIndex = 2;
            this.lblTopDichVu.Text = "Dịch vụ doanh thu cao nhất";
            this.lblTopDichVu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblBieuDoTronTieuDe
            //
            this.lblBieuDoTronTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBieuDoTronTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblBieuDoTronTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 0, 128);
            this.lblBieuDoTronTieuDe.Location = new System.Drawing.Point(3, 117);
            this.lblBieuDoTronTieuDe.Name = "lblBieuDoTronTieuDe";
            this.lblBieuDoTronTieuDe.Size = new System.Drawing.Size(321, 20);
            this.lblBieuDoTronTieuDe.TabIndex = 3;
            this.lblBieuDoTronTieuDe.Text = "Các dịch vụ được sử dụng";
            this.lblBieuDoTronTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlBieuDoTron
            //
            this.pnlBieuDoTron.BackColor = System.Drawing.Color.White;
            this.pnlBieuDoTron.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBieuDoTron.Location = new System.Drawing.Point(3, 143);
            this.pnlBieuDoTron.Margin = new System.Windows.Forms.Padding(3);
            this.pnlBieuDoTron.Name = "pnlBieuDoTron";
            this.pnlBieuDoTron.Size = new System.Drawing.Size(321, 361);
            this.pnlBieuDoTron.TabIndex = 4;
            this.pnlBieuDoTron.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBieuDoTron_Paint);
            //
            // pnlPhai
            //
            this.pnlPhai.ColumnCount = 1;
            this.pnlPhai.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlPhai.Controls.Add(this.lblBarDoanhThuTieuDe, 0, 0);
            this.pnlPhai.Controls.Add(this.pnlBarDoanhThu, 0, 1);
            this.pnlPhai.Controls.Add(this.lblBarSoPhongTieuDe, 0, 2);
            this.pnlPhai.Controls.Add(this.pnlBarSoPhong, 0, 3);
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhai.Location = new System.Drawing.Point(336, 3);
            this.pnlPhai.Margin = new System.Windows.Forms.Padding(6);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.RowCount = 4;
            this.pnlPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.pnlPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.pnlPhai.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlPhai.Size = new System.Drawing.Size(538, 507);
            this.pnlPhai.TabIndex = 1;
            //
            // lblBarDoanhThuTieuDe
            //
            this.lblBarDoanhThuTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBarDoanhThuTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblBarDoanhThuTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 0, 128);
            this.lblBarDoanhThuTieuDe.Location = new System.Drawing.Point(3, 3);
            this.lblBarDoanhThuTieuDe.Name = "lblBarDoanhThuTieuDe";
            this.lblBarDoanhThuTieuDe.Size = new System.Drawing.Size(532, 20);
            this.lblBarDoanhThuTieuDe.TabIndex = 0;
            this.lblBarDoanhThuTieuDe.Text = "Doanh thu thuê phòng theo loại phòng";
            this.lblBarDoanhThuTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlBarDoanhThu
            //
            this.pnlBarDoanhThu.BackColor = System.Drawing.Color.White;
            this.pnlBarDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarDoanhThu.Location = new System.Drawing.Point(3, 29);
            this.pnlBarDoanhThu.Margin = new System.Windows.Forms.Padding(3);
            this.pnlBarDoanhThu.Name = "pnlBarDoanhThu";
            this.pnlBarDoanhThu.Size = new System.Drawing.Size(532, 221);
            this.pnlBarDoanhThu.TabIndex = 1;
            this.pnlBarDoanhThu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBarDoanhThu_Paint);
            //
            // lblBarSoPhongTieuDe
            //
            this.lblBarSoPhongTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBarSoPhongTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblBarSoPhongTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 0, 128);
            this.lblBarSoPhongTieuDe.Location = new System.Drawing.Point(3, 253);
            this.lblBarSoPhongTieuDe.Name = "lblBarSoPhongTieuDe";
            this.lblBarSoPhongTieuDe.Size = new System.Drawing.Size(532, 20);
            this.lblBarSoPhongTieuDe.TabIndex = 2;
            this.lblBarSoPhongTieuDe.Text = "Số phòng được đặt theo loại phòng";
            this.lblBarSoPhongTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlBarSoPhong
            //
            this.pnlBarSoPhong.BackColor = System.Drawing.Color.White;
            this.pnlBarSoPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarSoPhong.Location = new System.Drawing.Point(3, 279);
            this.pnlBarSoPhong.Margin = new System.Windows.Forms.Padding(3);
            this.pnlBarSoPhong.Name = "pnlBarSoPhong";
            this.pnlBarSoPhong.Size = new System.Drawing.Size(532, 225);
            this.pnlBarSoPhong.TabIndex = 3;
            this.pnlBarSoPhong.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBarSoPhong_Paint);
            //
            // FormBaoCaoThongKe
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.ClientSize = new System.Drawing.Size(886, 674);
            this.Controls.Add(this.tblRoot);
            this.Name = "FormBaoCaoThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo thống kê kinh doanh";
            this.Load += new System.EventHandler(this.FormBaoCaoThongKe_Load);
            this.tblRoot.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.cardPhong.ResumeLayout(false);
            this.cardPhong.PerformLayout();
            this.cardDichVu.ResumeLayout(false);
            this.cardDichVu.PerformLayout();
            this.cardSoPhong.ResumeLayout(false);
            this.cardSoPhong.PerformLayout();
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlTrai.ResumeLayout(false);
            this.pnlPhai.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblRoot;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXemThongKe;
        private System.Windows.Forms.TableLayoutPanel pnlCards;
        private System.Windows.Forms.Panel cardPhong;
        private System.Windows.Forms.Label lblCardPhong;
        private System.Windows.Forms.Label lblDoanhThuPhong;
        private System.Windows.Forms.Panel cardDichVu;
        private System.Windows.Forms.Label lblCardDichVu;
        private System.Windows.Forms.Label lblDoanhThuDichVu;
        private System.Windows.Forms.Panel cardSoPhong;
        private System.Windows.Forms.Label lblCardSoPhong;
        private System.Windows.Forms.Label lblSoPhongDat;
        private System.Windows.Forms.TableLayoutPanel pnlNoiDung;
        private System.Windows.Forms.TableLayoutPanel pnlTrai;
        private System.Windows.Forms.Label lblTopLoaiPhongDoanhThu;
        private System.Windows.Forms.Label lblTopLoaiPhongDat;
        private System.Windows.Forms.Label lblTopDichVu;
        private System.Windows.Forms.Label lblBieuDoTronTieuDe;
        private System.Windows.Forms.Panel pnlBieuDoTron;
        private System.Windows.Forms.TableLayoutPanel pnlPhai;
        private System.Windows.Forms.Label lblBarDoanhThuTieuDe;
        private System.Windows.Forms.Panel pnlBarDoanhThu;
        private System.Windows.Forms.Label lblBarSoPhongTieuDe;
        private System.Windows.Forms.Panel pnlBarSoPhong;
    }
}
