namespace DoAn.QuanLy
{
    partial class QuanLyMenu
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
            this.txt_search = new System.Windows.Forms.TextBox();
            this.dgv_menu = new System.Windows.Forms.DataGridView();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_mon = new System.Windows.Forms.TextBox();
            this.txt_gia = new System.Windows.Forms.TextBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.btn_update = new System.Windows.Forms.Button();
            this.cb_danhMuc = new System.Windows.Forms.ComboBox();
            this.btn_delete = new System.Windows.Forms.Button();
            this.cb_trangThai = new System.Windows.Forms.ComboBox();
            this.btn_hinhAnh = new System.Windows.Forms.Button();
            this.btn_reset = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_searchList = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtBox_list = new System.Windows.Forms.TextBox();
            this.btn_addList = new System.Windows.Forms.Button();
            this.btn_resetList = new System.Windows.Forms.Button();
            this.btn_deleteList = new System.Windows.Forms.Button();
            this.btn_updateList = new System.Windows.Forms.Button();
            this.dgv_list = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_menu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_list)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_search
            // 
            this.txt_search.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_search.Location = new System.Drawing.Point(113, 6);
            this.txt_search.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(351, 30);
            this.txt_search.TabIndex = 0;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            // 
            // dgv_menu
            // 
            this.dgv_menu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_menu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_menu.BackgroundColor = System.Drawing.Color.White;
            this.dgv_menu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_menu.ColumnHeadersHeight = 30;
            this.dgv_menu.Location = new System.Drawing.Point(11, 42);
            this.dgv_menu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv_menu.Name = "dgv_menu";
            this.dgv_menu.RowHeadersVisible = false;
            this.dgv_menu.RowHeadersWidth = 51;
            this.dgv_menu.Size = new System.Drawing.Size(700, 434);
            this.dgv_menu.TabIndex = 4;
            this.dgv_menu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_menu_CellClick);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(13, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 23);
            this.label6.TabIndex = 13;
            this.label6.Text = "Tìm kiếm:";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tên món:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 5;
            this.label2.Text = "Giá bán:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Danh mục:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 14;
            this.label4.Text = "Hình ảnh:";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(20, 290);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 23);
            this.label5.TabIndex = 11;
            this.label5.Text = "Trạng thái:";
            // 
            // txt_mon
            // 
            this.txt_mon.Location = new System.Drawing.Point(120, 27);
            this.txt_mon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_mon.Name = "txt_mon";
            this.txt_mon.Size = new System.Drawing.Size(320, 27);
            this.txt_mon.TabIndex = 13;
            this.txt_mon.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_mon_KeyPress);
            // 
            // txt_gia
            // 
            this.txt_gia.Location = new System.Drawing.Point(120, 66);
            this.txt_gia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_gia.Name = "txt_gia";
            this.txt_gia.Size = new System.Drawing.Size(320, 27);
            this.txt_gia.TabIndex = 9;
            this.txt_gia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_gia_KeyPress);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(20, 340);
            this.btn_add.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(95, 37);
            this.btn_add.TabIndex = 2;
            this.btn_add.Text = "Thêm";
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // pictureBox
            // 
            this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox.Location = new System.Drawing.Point(120, 150);
            this.pictureBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(141, 120);
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            // 
            // btn_update
            // 
            this.btn_update.Location = new System.Drawing.Point(125, 340);
            this.btn_update.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(95, 37);
            this.btn_update.TabIndex = 10;
            this.btn_update.Text = "Sửa";
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // cb_danhMuc
            // 
            this.cb_danhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_danhMuc.Location = new System.Drawing.Point(120, 107);
            this.cb_danhMuc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_danhMuc.Name = "cb_danhMuc";
            this.cb_danhMuc.Size = new System.Drawing.Size(320, 28);
            this.cb_danhMuc.TabIndex = 8;
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(229, 340);
            this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(95, 37);
            this.btn_delete.TabIndex = 3;
            this.btn_delete.Text = "Xóa";
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // cb_trangThai
            // 
            this.cb_trangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_trangThai.Location = new System.Drawing.Point(120, 287);
            this.cb_trangThai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_trangThai.Name = "cb_trangThai";
            this.cb_trangThai.Size = new System.Drawing.Size(320, 28);
            this.cb_trangThai.TabIndex = 7;
            // 
            // btn_hinhAnh
            // 
            this.btn_hinhAnh.Location = new System.Drawing.Point(269, 150);
            this.btn_hinhAnh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_hinhAnh.Name = "btn_hinhAnh";
            this.btn_hinhAnh.Size = new System.Drawing.Size(171, 34);
            this.btn_hinhAnh.TabIndex = 12;
            this.btn_hinhAnh.Text = "Chọn hình ảnh...";
            this.btn_hinhAnh.Click += new System.EventHandler(this.btn_hinhAnh_Click);
            // 
            // btn_reset
            // 
            this.btn_reset.Location = new System.Drawing.Point(335, 340);
            this.btn_reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(95, 37);
            this.btn_reset.TabIndex = 6;
            this.btn_reset.Text = "Làm mới";
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControl1.Location = new System.Drawing.Point(16, 4);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1211, 537);
            this.tabControl1.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.dgv_menu);
            this.tabPage1.Controls.Add(this.txt_search);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.tabPage1.Size = new System.Drawing.Size(1203, 504);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Thông tin món";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.pictureBox);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btn_add);
            this.groupBox1.Controls.Add(this.btn_delete);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btn_reset);
            this.groupBox1.Controls.Add(this.cb_trangThai);
            this.groupBox1.Controls.Add(this.cb_danhMuc);
            this.groupBox1.Controls.Add(this.txt_gia);
            this.groupBox1.Controls.Add(this.btn_update);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btn_hinhAnh);
            this.groupBox1.Controls.Add(this.txt_mon);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(725, 6);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(465, 476);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chi tiết món ăn";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.txt_searchList);
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Controls.Add(this.dgv_list);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.tabPage2.Size = new System.Drawing.Size(1203, 504);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Quản lý danh mục";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(12, 14);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 23);
            this.label7.TabIndex = 18;
            this.label7.Text = "Tìm kiếm:";
            // 
            // txt_searchList
            // 
            this.txt_searchList.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_searchList.Location = new System.Drawing.Point(112, 10);
            this.txt_searchList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_searchList.Name = "txt_searchList";
            this.txt_searchList.Size = new System.Drawing.Size(351, 30);
            this.txt_searchList.TabIndex = 17;
            this.txt_searchList.TextChanged += new System.EventHandler(this.txt_searchList_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.txtBox_list);
            this.groupBox2.Controls.Add(this.btn_addList);
            this.groupBox2.Controls.Add(this.btn_resetList);
            this.groupBox2.Controls.Add(this.btn_deleteList);
            this.groupBox2.Controls.Add(this.btn_updateList);
            this.groupBox2.Location = new System.Drawing.Point(725, 10);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(465, 180);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thông tin danh mục";
            // 
            // txtBox_list
            // 
            this.txtBox_list.Location = new System.Drawing.Point(20, 39);
            this.txtBox_list.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBox_list.Name = "txtBox_list";
            this.txtBox_list.Size = new System.Drawing.Size(425, 27);
            this.txtBox_list.TabIndex = 0;
            // 
            // btn_addList
            // 
            this.btn_addList.Location = new System.Drawing.Point(20, 95);
            this.btn_addList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_addList.Name = "btn_addList";
            this.btn_addList.Size = new System.Drawing.Size(95, 37);
            this.btn_addList.TabIndex = 1;
            this.btn_addList.Text = "Thêm";
            this.btn_addList.Click += new System.EventHandler(this.btn_addList_Click);
            // 
            // btn_resetList
            // 
            this.btn_resetList.Location = new System.Drawing.Point(335, 95);
            this.btn_resetList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_resetList.Name = "btn_resetList";
            this.btn_resetList.Size = new System.Drawing.Size(95, 37);
            this.btn_resetList.TabIndex = 2;
            this.btn_resetList.Text = "Làm mới";
            this.btn_resetList.Click += new System.EventHandler(this.btn_resetList_Click);
            // 
            // btn_deleteList
            // 
            this.btn_deleteList.Location = new System.Drawing.Point(229, 95);
            this.btn_deleteList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_deleteList.Name = "btn_deleteList";
            this.btn_deleteList.Size = new System.Drawing.Size(95, 37);
            this.btn_deleteList.TabIndex = 3;
            this.btn_deleteList.Text = "Xóa";
            this.btn_deleteList.Click += new System.EventHandler(this.btn_deleteList_Click);
            // 
            // btn_updateList
            // 
            this.btn_updateList.Location = new System.Drawing.Point(125, 95);
            this.btn_updateList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_updateList.Name = "btn_updateList";
            this.btn_updateList.Size = new System.Drawing.Size(95, 37);
            this.btn_updateList.TabIndex = 4;
            this.btn_updateList.Text = "Sửa";
            this.btn_updateList.Click += new System.EventHandler(this.btn_updateList_Click);
            // 
            // dgv_list
            // 
            this.dgv_list.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_list.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_list.BackgroundColor = System.Drawing.Color.White;
            this.dgv_list.ColumnHeadersHeight = 29;
            this.dgv_list.Location = new System.Drawing.Point(11, 49);
            this.dgv_list.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv_list.Name = "dgv_list";
            this.dgv_list.RowHeadersVisible = false;
            this.dgv_list.RowHeadersWidth = 51;
            this.dgv_list.Size = new System.Drawing.Size(700, 437);
            this.dgv_list.TabIndex = 16;
            this.dgv_list.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_list_CellClick);
            // 
            // QuanLyMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1245, 561);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MinimumSize = new System.Drawing.Size(999, 598);
            this.Name = "QuanLyMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống quản lý thực đơn";
            this.Load += new System.EventHandler(this.QuanLyMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_menu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_list)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.TextBox txt_search;
        private System.Windows.Forms.DataGridView dgv_menu;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_mon;
        private System.Windows.Forms.TextBox txt_gia;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.ComboBox cb_danhMuc;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.ComboBox cb_trangThai;
        private System.Windows.Forms.Button btn_hinhAnh;
        private System.Windows.Forms.Button btn_reset;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btn_resetList;
        private System.Windows.Forms.Button btn_addList;
        private System.Windows.Forms.Button btn_deleteList;
        private System.Windows.Forms.Button btn_updateList;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.DataGridView dgv_list;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtBox_list;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_searchList;
    }
}