namespace DoAn.QuanLy
{
    partial class XemDoanhThu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XemDoanhThu));
            this.panel_Body = new System.Windows.Forms.Panel();
            this.btn_reset = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.btn_thongKe = new System.Windows.Forms.Button();
            this.dtp_to = new System.Windows.Forms.DateTimePicker();
            this.dtp_from = new System.Windows.Forms.DateTimePicker();

            // Thêm Label phụ để giao diện rõ ràng hơn (nếu bạn muốn thêm vào Designer)
            this.panel_Body.SuspendLayout();
            this.SuspendLayout();

            // 
            // panel_Body
            // 
            this.panel_Body.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel_Body.BackgroundImage")));
            this.panel_Body.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel_Body.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panel_Body.Controls.Add(this.btn_reset);
            this.panel_Body.Controls.Add(this.reportViewer1);
            this.panel_Body.Controls.Add(this.btn_thongKe);
            this.panel_Body.Controls.Add(this.dtp_to);
            this.panel_Body.Controls.Add(this.dtp_from);
            this.panel_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Body.Location = new System.Drawing.Point(0, 0);
            this.panel_Body.Name = "panel_Body";
            this.panel_Body.Size = new System.Drawing.Size(900, 600); // Tăng kích thước mặc định cho thoáng
            this.panel_Body.TabIndex = 7;

            // 
            // dtp_from (Từ ngày)
            // 
            this.dtp_from.CalendarFont = new System.Drawing.Font("Segoe UI", 9F);
            this.dtp_from.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtp_from.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_from.Location = new System.Drawing.Point(20, 25);
            this.dtp_from.Name = "dtp_from";
            this.dtp_from.Size = new System.Drawing.Size(150, 30);
            this.dtp_from.TabIndex = 0;

            // 
            // dtp_to (Đến ngày)
            // 
            this.dtp_to.CalendarFont = new System.Drawing.Font("Segoe UI", 9F);
            this.dtp_to.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtp_to.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_to.Location = new System.Drawing.Point(190, 25);
            this.dtp_to.Name = "dtp_to";
            this.dtp_to.Size = new System.Drawing.Size(150, 30);
            this.dtp_to.TabIndex = 1;

            // 
            // btn_thongKe (Nút chính - Neo bên Trái)
            // 
            this.btn_thongKe.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btn_thongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_thongKe.FlatAppearance.BorderSize = 0;
            this.btn_thongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_thongKe.Font = new System.Drawing.Font("Segoe UI Bold", 9F);
            this.btn_thongKe.ForeColor = System.Drawing.Color.White;
            this.btn_thongKe.Location = new System.Drawing.Point(360, 22);
            this.btn_thongKe.Name = "btn_thongKe";
            this.btn_thongKe.Size = new System.Drawing.Size(110, 35);
            this.btn_thongKe.TabIndex = 3;
            this.btn_thongKe.Text = "THỐNG KÊ";
            this.btn_thongKe.UseVisualStyleBackColor = false;
            this.btn_thongKe.Click += new System.EventHandler(this.btn_thongKe_Click);

            // 
            // btn_reset (Nút phụ - Neo bên Trái)
            // 
            this.btn_reset.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.btn_reset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_reset.FlatAppearance.BorderSize = 0;
            this.btn_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_reset.Font = new System.Drawing.Font("Segoe UI Bold", 9F);
            this.btn_reset.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.btn_reset.Location = new System.Drawing.Point(480, 22);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(110, 35);
            this.btn_reset.TabIndex = 5;
            this.btn_reset.Text = "LÀM MỚI";
            this.btn_reset.UseVisualStyleBackColor = false;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);

            // 
            // reportViewer1 (CO GIÃN THEO FORM)
            // 
            this.reportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                    | System.Windows.Forms.AnchorStyles.Left)
                    | System.Windows.Forms.AnchorStyles.Right)));
            this.reportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.reportViewer1.Location = new System.Drawing.Point(20, 80);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(860, 500);
            this.reportViewer1.TabIndex = 4;

            // 
            // XemDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.panel_Body);
            this.MinimumSize = new System.Drawing.Size(800, 500); // Giới hạn thu nhỏ tối thiểu
            this.Name = "XemDoanhThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo Cáo Doanh Thu";
            this.Load += new System.EventHandler(this.XemDoanhThu_Load);
            this.panel_Body.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel_Body;
        private System.Windows.Forms.DateTimePicker dtp_from;
        private System.Windows.Forms.Button btn_thongKe;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.DateTimePicker dtp_to;
        private System.Windows.Forms.Button btn_reset;
    }
}