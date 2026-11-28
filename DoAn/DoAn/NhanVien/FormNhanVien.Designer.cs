namespace DoAn
{
    partial class FormNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNhanVien));
            this.panel_Body = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_logout = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btn_DanhSachHoaDon = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btn_HoSoTaiKhoan = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btn_DatNuoc = new Guna.UI2.WinForms.Guna2GradientButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            // 
            // panel_Body (Khu vực hiển thị nội dung chính)
            // 
            this.panel_Body.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel_Body.BackgroundImage")));
            this.panel_Body.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Body.Location = new System.Drawing.Point(230, 0);
            this.panel_Body.Name = "panel_Body";
            this.panel_Body.Size = new System.Drawing.Size(837, 554);
            this.panel_Body.TabIndex = 8;

            // 
            // panel1 (Thanh Menu bên trái)
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btn_logout);
            this.panel1.Controls.Add(this.btn_DanhSachHoaDon);
            this.panel1.Controls.Add(this.btn_HoSoTaiKhoan);
            this.panel1.Controls.Add(this.btn_DatNuoc);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(230, 554);
            this.panel1.TabIndex = 7;

            // --- CẤU HÌNH CÁC NÚT BẤM (Guna2GradientButton) ---

            // btn_DatNuoc
            this.btn_DatNuoc.Animated = true;
            this.btn_DatNuoc.BackColor = System.Drawing.Color.Transparent;
            this.btn_DatNuoc.BorderRadius = 15;
            this.btn_DatNuoc.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton; // Giữ trạng thái khi nhấn
            this.btn_DatNuoc.CheckedState.FillColor = System.Drawing.Color.FromArgb(0, 198, 255);
            this.btn_DatNuoc.CheckedState.FillColor2 = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_DatNuoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_DatNuoc.FillColor = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_DatNuoc.FillColor2 = System.Drawing.Color.FromArgb(0, 71, 140);
            this.btn_DatNuoc.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_DatNuoc.ForeColor = System.Drawing.Color.White;
            this.btn_DatNuoc.HoverState.FillColor = System.Drawing.Color.FromArgb(0, 198, 255);
            this.btn_DatNuoc.HoverState.FillColor2 = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_DatNuoc.Location = new System.Drawing.Point(15, 130);
            this.btn_DatNuoc.Name = "btn_DatNuoc";
            this.btn_DatNuoc.Size = new System.Drawing.Size(200, 45);
            this.btn_DatNuoc.TabIndex = 1;
            this.btn_DatNuoc.Text = "Đặt nước";
            this.btn_DatNuoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_DatNuoc.UseTransparentBackground = true;
            this.btn_DatNuoc.Click += new System.EventHandler(this.btn_DatNuoc_Click);

            // btn_HoSoTaiKhoan
            this.btn_HoSoTaiKhoan.Animated = true;
            this.btn_HoSoTaiKhoan.BackColor = System.Drawing.Color.Transparent;
            this.btn_HoSoTaiKhoan.BorderRadius = 15;
            this.btn_HoSoTaiKhoan.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_HoSoTaiKhoan.CheckedState.FillColor = System.Drawing.Color.FromArgb(0, 198, 255);
            this.btn_HoSoTaiKhoan.CheckedState.FillColor2 = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_HoSoTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_HoSoTaiKhoan.FillColor = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_HoSoTaiKhoan.FillColor2 = System.Drawing.Color.FromArgb(0, 71, 140);
            this.btn_HoSoTaiKhoan.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_HoSoTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.btn_HoSoTaiKhoan.HoverState.FillColor = System.Drawing.Color.FromArgb(0, 198, 255);
            this.btn_HoSoTaiKhoan.HoverState.FillColor2 = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_HoSoTaiKhoan.Location = new System.Drawing.Point(15, 190);
            this.btn_HoSoTaiKhoan.Name = "btn_HoSoTaiKhoan";
            this.btn_HoSoTaiKhoan.Size = new System.Drawing.Size(200, 45);
            this.btn_HoSoTaiKhoan.TabIndex = 2;
            this.btn_HoSoTaiKhoan.Text = "Hồ sơ tài khoản";
            this.btn_HoSoTaiKhoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_HoSoTaiKhoan.UseTransparentBackground = true;
            this.btn_HoSoTaiKhoan.Click += new System.EventHandler(this.btn_HoSoTaiKhoan_Click_1);

            // btn_DanhSachHoaDon
            this.btn_DanhSachHoaDon.Animated = true;
            this.btn_DanhSachHoaDon.BackColor = System.Drawing.Color.Transparent;
            this.btn_DanhSachHoaDon.BorderRadius = 15;
            this.btn_DanhSachHoaDon.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btn_DanhSachHoaDon.CheckedState.FillColor = System.Drawing.Color.FromArgb(0, 198, 255);
            this.btn_DanhSachHoaDon.CheckedState.FillColor2 = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_DanhSachHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_DanhSachHoaDon.FillColor = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_DanhSachHoaDon.FillColor2 = System.Drawing.Color.FromArgb(0, 71, 140);
            this.btn_DanhSachHoaDon.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btn_DanhSachHoaDon.ForeColor = System.Drawing.Color.White;
            this.btn_DanhSachHoaDon.HoverState.FillColor = System.Drawing.Color.FromArgb(0, 198, 255);
            this.btn_DanhSachHoaDon.HoverState.FillColor2 = System.Drawing.Color.FromArgb(0, 114, 198);
            this.btn_DanhSachHoaDon.Location = new System.Drawing.Point(15, 250);
            this.btn_DanhSachHoaDon.Name = "btn_DanhSachHoaDon";
            this.btn_DanhSachHoaDon.Size = new System.Drawing.Size(200, 45);
            this.btn_DanhSachHoaDon.TabIndex = 5;
            this.btn_DanhSachHoaDon.Text = "Danh sách hóa đơn";
            this.btn_DanhSachHoaDon.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_DanhSachHoaDon.UseTransparentBackground = true;
            this.btn_DanhSachHoaDon.Click += new System.EventHandler(this.btn_DanhSachHoaDon_Click_1);

            // btn_logout
            this.btn_logout.Animated = true;
            this.btn_logout.BackColor = System.Drawing.Color.Transparent;
            this.btn_logout.BorderRadius = 15;
            this.btn_logout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_logout.FillColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btn_logout.FillColor2 = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btn_logout.Font = new System.Drawing.Font("Segoe UI Bold", 9.5F);
            this.btn_logout.ForeColor = System.Drawing.Color.White;
            this.btn_logout.HoverState.FillColor = System.Drawing.Color.FromArgb(255, 107, 107);
            this.btn_logout.Location = new System.Drawing.Point(15, 485);
            this.btn_logout.Name = "btn_logout";
            this.btn_logout.Size = new System.Drawing.Size(200, 45);
            this.btn_logout.TabIndex = 6;
            this.btn_logout.Text = "Đăng xuất";
            this.btn_logout.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_logout.UseTransparentBackground = true;
            this.btn_logout.Click += new System.EventHandler(this.btn_logout_Click);

            // pictureBox1 (Logo)
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(65, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;

            // --- CẤU HÌNH FORM CHÍNH ---
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.panel_Body);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.Name = "FormNhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phần Mềm Nhân Viên - Dashboard";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel panel_Body;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2GradientButton btn_logout;
        private Guna.UI2.WinForms.Guna2GradientButton btn_DanhSachHoaDon;
        private Guna.UI2.WinForms.Guna2GradientButton btn_HoSoTaiKhoan;
        private Guna.UI2.WinForms.Guna2GradientButton btn_DatNuoc;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}