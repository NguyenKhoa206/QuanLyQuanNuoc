namespace DoAn
{
    partial class QuanLyNhanVien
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBox_taiKhoan = new System.Windows.Forms.TextBox();
            this.txtBox_Password = new System.Windows.Forms.TextBox();
            this.txtBox_hoTen = new System.Windows.Forms.TextBox();
            this.txtBox_email = new System.Windows.Forms.TextBox();
            this.txtBox_sdt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.checkBox_hide = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.cbBox_gioitinh = new System.Windows.Forms.ComboBox();
            this.cbBox_chucvu = new System.Windows.Forms.ComboBox();
            this.cbBox_vaiTro = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_reset = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label1.Location = new System.Drawing.Point(40, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 23);
            this.label1.TabIndex = 31;
            this.label1.Text = "Tài khoản:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label2.Location = new System.Drawing.Point(40, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 23);
            this.label2.TabIndex = 30;
            this.label2.Text = "Mật khẩu:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label3.Location = new System.Drawing.Point(500, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 23);
            this.label3.TabIndex = 29;
            this.label3.Text = "Họ tên:";
            // 
            // txtBox_taiKhoan
            // 
            this.txtBox_taiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBox_taiKhoan.Location = new System.Drawing.Point(160, 22);
            this.txtBox_taiKhoan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBox_taiKhoan.Name = "txtBox_taiKhoan";
            this.txtBox_taiKhoan.Size = new System.Drawing.Size(249, 30);
            this.txtBox_taiKhoan.TabIndex = 28;
            this.txtBox_taiKhoan.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.KhongChoSpace_KeyPress);
            // 
            // txtBox_Password
            // 
            this.txtBox_Password.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBox_Password.Location = new System.Drawing.Point(160, 66);
            this.txtBox_Password.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBox_Password.Name = "txtBox_Password";
            this.txtBox_Password.Size = new System.Drawing.Size(249, 30);
            this.txtBox_Password.TabIndex = 27;
            this.txtBox_Password.UseSystemPasswordChar = true;
            this.txtBox_Password.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.KhongChoSpace_KeyPress);
            // 
            // txtBox_hoTen
            // 
            this.txtBox_hoTen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBox_hoTen.Location = new System.Drawing.Point(620, 22);
            this.txtBox_hoTen.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBox_hoTen.Name = "txtBox_hoTen";
            this.txtBox_hoTen.Size = new System.Drawing.Size(300, 30);
            this.txtBox_hoTen.TabIndex = 26;
            // 
            // txtBox_email
            // 
            this.txtBox_email.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBox_email.Location = new System.Drawing.Point(620, 112);
            this.txtBox_email.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBox_email.Name = "txtBox_email";
            this.txtBox_email.Size = new System.Drawing.Size(300, 30);
            this.txtBox_email.TabIndex = 21;
            this.txtBox_email.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.KhongChoSpace_KeyPress);
            // 
            // txtBox_sdt
            // 
            this.txtBox_sdt.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBox_sdt.Location = new System.Drawing.Point(620, 66);
            this.txtBox_sdt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBox_sdt.Name = "txtBox_sdt";
            this.txtBox_sdt.Size = new System.Drawing.Size(300, 30);
            this.txtBox_sdt.TabIndex = 22;
            this.txtBox_sdt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBox_sdt_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label4.Location = new System.Drawing.Point(500, 206);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 23);
            this.label4.TabIndex = 23;
            this.label4.Text = "Chức vụ:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label5.Location = new System.Drawing.Point(500, 114);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 23);
            this.label5.TabIndex = 24;
            this.label5.Text = "Email:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label6.Location = new System.Drawing.Point(500, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 23);
            this.label6.TabIndex = 25;
            this.label6.Text = "SĐT:";
            // 
            // checkBox_hide
            // 
            this.checkBox_hide.AutoSize = true;
            this.checkBox_hide.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBox_hide.Location = new System.Drawing.Point(160, 150);
            this.checkBox_hide.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBox_hide.Name = "checkBox_hide";
            this.checkBox_hide.Size = new System.Drawing.Size(127, 24);
            this.checkBox_hide.TabIndex = 20;
            this.checkBox_hide.Text = "Hiện mật khẩu";
            this.checkBox_hide.CheckedChanged += new System.EventHandler(this.checkBox_hide_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(140)))));
            this.label7.Location = new System.Drawing.Point(40, 320);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(249, 28);
            this.label7.TabIndex = 19;
            this.label7.Text = "DANH SÁCH NHÂN VIÊN";
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(114)))), ((int)(((byte)(198)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(114)))), ((int)(((byte)(198)))));
            this.dataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView.ColumnHeadersHeight = 35;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.Location = new System.Drawing.Point(40, 359);
            this.dataGridView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowHeadersWidth = 51;
            this.dataGridView.RowTemplate.Height = 32;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(1060, 380);
            this.dataGridView.TabIndex = 18;
            this.dataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label9.Location = new System.Drawing.Point(500, 160);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 23);
            this.label9.TabIndex = 8;
            this.label9.Text = "Giới tính:";
            // 
            // cbBox_gioitinh
            // 
            this.cbBox_gioitinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBox_gioitinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbBox_gioitinh.Location = new System.Drawing.Point(620, 158);
            this.cbBox_gioitinh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbBox_gioitinh.Name = "cbBox_gioitinh";
            this.cbBox_gioitinh.Size = new System.Drawing.Size(120, 31);
            this.cbBox_gioitinh.TabIndex = 7;
            // 
            // cbBox_chucvu
            // 
            this.cbBox_chucvu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBox_chucvu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbBox_chucvu.Location = new System.Drawing.Point(620, 202);
            this.cbBox_chucvu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbBox_chucvu.Name = "cbBox_chucvu";
            this.cbBox_chucvu.Size = new System.Drawing.Size(180, 31);
            this.cbBox_chucvu.TabIndex = 6;
            // 
            // cbBox_vaiTro
            // 
            this.cbBox_vaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBox_vaiTro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbBox_vaiTro.Location = new System.Drawing.Point(160, 112);
            this.cbBox_vaiTro.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbBox_vaiTro.Name = "cbBox_vaiTro";
            this.cbBox_vaiTro.Size = new System.Drawing.Size(249, 31);
            this.cbBox_vaiTro.TabIndex = 4;
            this.cbBox_vaiTro.SelectedIndexChanged += new System.EventHandler(this.cbBox_vaiTro_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label8.Location = new System.Drawing.Point(40, 114);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 23);
            this.label8.TabIndex = 5;
            this.label8.Text = "Vai trò:";
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btn_add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_add.ForeColor = System.Drawing.Color.White;
            this.btn_add.Location = new System.Drawing.Point(40, 260);
            this.btn_add.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(100, 37);
            this.btn_add.TabIndex = 3;
            this.btn_add.Text = "THÊM";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btn_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_delete.ForeColor = System.Drawing.Color.White;
            this.btn_delete.Location = new System.Drawing.Point(269, 260);
            this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(100, 37);
            this.btn_delete.TabIndex = 2;
            this.btn_delete.Text = "XÓA";
            this.btn_delete.UseVisualStyleBackColor = false;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btn_update.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_update.ForeColor = System.Drawing.Color.White;
            this.btn_update.Location = new System.Drawing.Point(155, 260);
            this.btn_update.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(100, 37);
            this.btn_update.TabIndex = 1;
            this.btn_update.Text = "SỬA";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_reset
            // 
            this.btn_reset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_reset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btn_reset.Location = new System.Drawing.Point(385, 260);
            this.btn_reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(109, 37);
            this.btn_reset.TabIndex = 0;
            this.btn_reset.Text = "LÀM MỚI";
            this.btn_reset.UseVisualStyleBackColor = false;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // QuanLyNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1144, 786);
            this.Controls.Add(this.btn_reset);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.cbBox_vaiTro);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cbBox_chucvu);
            this.Controls.Add(this.cbBox_gioitinh);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.checkBox_hide);
            this.Controls.Add(this.txtBox_email);
            this.Controls.Add(this.txtBox_sdt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtBox_hoTen);
            this.Controls.Add(this.txtBox_Password);
            this.Controls.Add(this.txtBox_taiKhoan);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MinimumSize = new System.Drawing.Size(999, 698);
            this.Name = "QuanLyNhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Nhân viên";
            this.Load += new System.EventHandler(this.QuanLyNhanVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBox_taiKhoan;
        private System.Windows.Forms.TextBox txtBox_Password;
        private System.Windows.Forms.TextBox txtBox_hoTen;
        private System.Windows.Forms.TextBox txtBox_email;
        private System.Windows.Forms.TextBox txtBox_sdt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox checkBox_hide;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbBox_gioitinh;
        private System.Windows.Forms.ComboBox cbBox_chucvu;
        private System.Windows.Forms.ComboBox cbBox_vaiTro;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_reset;
    }
}