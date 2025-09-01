namespace ThaoTacForm
{
    partial class frm_KhachHang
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
            this.label2 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_TimKH = new System.Windows.Forms.Button();
            this.txt_NameTimKH = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txt_Tuoi = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.rd_Nu = new System.Windows.Forms.RadioButton();
            this.rd_Nam = new System.Windows.Forms.RadioButton();
            this.dtp_NgaySinh = new System.Windows.Forms.DateTimePicker();
            this.txt_DienThoai = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_DiaChi = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_TenKH = new System.Windows.Forms.TextBox();
            this.txt_MaKH = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtgv_KhachHang = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_ViewKH = new System.Windows.Forms.Button();
            this.btn_XoaKH = new System.Windows.Forms.Button();
            this.btn_SuaKH = new System.Windows.Forms.Button();
            this.btn_ThemKH = new System.Windows.Forms.Button();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_KhachHang)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Họ Tên:";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Transparent;
            this.panel4.Controls.Add(this.btn_TimKH);
            this.panel4.Controls.Add(this.txt_NameTimKH);
            this.panel4.Location = new System.Drawing.Point(532, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(378, 81);
            this.panel4.TabIndex = 10;
            // 
            // btn_TimKH
            // 
            this.btn_TimKH.BackColor = System.Drawing.Color.Khaki;
            this.btn_TimKH.FlatAppearance.BorderSize = 0;
            this.btn_TimKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TimKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKH.Image = global::ThaoTacForm.Properties.Resources.search_alt_2_regular_24;
            this.btn_TimKH.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TimKH.Location = new System.Drawing.Point(267, 19);
            this.btn_TimKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_TimKH.Name = "btn_TimKH";
            this.btn_TimKH.Size = new System.Drawing.Size(101, 48);
            this.btn_TimKH.TabIndex = 4;
            this.btn_TimKH.Text = "TÌM";
            this.btn_TimKH.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_TimKH.UseVisualStyleBackColor = false;
            this.btn_TimKH.Click += new System.EventHandler(this.btn_TimKH_Click);
            // 
            // txt_NameTimKH
            // 
            this.txt_NameTimKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_NameTimKH.Location = new System.Drawing.Point(76, 36);
            this.txt_NameTimKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_NameTimKH.Multiline = true;
            this.txt_NameTimKH.Name = "txt_NameTimKH";
            this.txt_NameTimKH.Size = new System.Drawing.Size(177, 25);
            this.txt_NameTimKH.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Controls.Add(this.txt_Tuoi);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.rd_Nu);
            this.panel3.Controls.Add(this.rd_Nam);
            this.panel3.Controls.Add(this.dtp_NgaySinh);
            this.panel3.Controls.Add(this.txt_DienThoai);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.txt_DiaChi);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.txt_TenKH);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.txt_MaKH);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(532, 83);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(378, 336);
            this.panel3.TabIndex = 9;
            // 
            // txt_Tuoi
            // 
            this.txt_Tuoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Tuoi.Location = new System.Drawing.Point(159, 209);
            this.txt_Tuoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_Tuoi.Multiline = true;
            this.txt_Tuoi.Name = "txt_Tuoi";
            this.txt_Tuoi.Size = new System.Drawing.Size(127, 25);
            this.txt_Tuoi.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(30, 210);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 24);
            this.label7.TabIndex = 15;
            this.label7.Text = "Tuổi:";
            // 
            // rd_Nu
            // 
            this.rd_Nu.AutoSize = true;
            this.rd_Nu.Location = new System.Drawing.Point(236, 125);
            this.rd_Nu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rd_Nu.Name = "rd_Nu";
            this.rd_Nu.Size = new System.Drawing.Size(44, 21);
            this.rd_Nu.TabIndex = 14;
            this.rd_Nu.TabStop = true;
            this.rd_Nu.Text = "Nữ";
            this.rd_Nu.UseVisualStyleBackColor = true;
            // 
            // rd_Nam
            // 
            this.rd_Nam.AutoSize = true;
            this.rd_Nam.Location = new System.Drawing.Point(159, 125);
            this.rd_Nam.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rd_Nam.Name = "rd_Nam";
            this.rd_Nam.Size = new System.Drawing.Size(55, 21);
            this.rd_Nam.TabIndex = 13;
            this.rd_Nam.TabStop = true;
            this.rd_Nam.Text = "Nam";
            this.rd_Nam.UseVisualStyleBackColor = true;
            // 
            // dtp_NgaySinh
            // 
            this.dtp_NgaySinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_NgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_NgaySinh.Location = new System.Drawing.Point(159, 166);
            this.dtp_NgaySinh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtp_NgaySinh.Name = "dtp_NgaySinh";
            this.dtp_NgaySinh.Size = new System.Drawing.Size(189, 26);
            this.dtp_NgaySinh.TabIndex = 12;
            this.dtp_NgaySinh.ValueChanged += new System.EventHandler(this.dtp_NgaySinh_ValueChanged);
            // 
            // txt_DienThoai
            // 
            this.txt_DienThoai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_DienThoai.Location = new System.Drawing.Point(159, 306);
            this.txt_DienThoai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_DienThoai.Multiline = true;
            this.txt_DienThoai.Name = "txt_DienThoai";
            this.txt_DienThoai.Size = new System.Drawing.Size(189, 25);
            this.txt_DienThoai.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(30, 306);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 24);
            this.label6.TabIndex = 10;
            this.label6.Text = "SDT:";
            // 
            // txt_DiaChi
            // 
            this.txt_DiaChi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_DiaChi.Location = new System.Drawing.Point(159, 257);
            this.txt_DiaChi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_DiaChi.Multiline = true;
            this.txt_DiaChi.Name = "txt_DiaChi";
            this.txt_DiaChi.Size = new System.Drawing.Size(189, 25);
            this.txt_DiaChi.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(30, 258);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 24);
            this.label5.TabIndex = 8;
            this.label5.Text = "Địa chỉ:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(30, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 24);
            this.label4.TabIndex = 6;
            this.label4.Text = "Ngày sinh:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 24);
            this.label3.TabIndex = 4;
            this.label3.Text = "Giới tính:";
            // 
            // txt_TenKH
            // 
            this.txt_TenKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_TenKH.Location = new System.Drawing.Point(159, 66);
            this.txt_TenKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TenKH.Multiline = true;
            this.txt_TenKH.Name = "txt_TenKH";
            this.txt_TenKH.Size = new System.Drawing.Size(189, 25);
            this.txt_TenKH.TabIndex = 3;
            // 
            // txt_MaKH
            // 
            this.txt_MaKH.Location = new System.Drawing.Point(159, 9);
            this.txt_MaKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_MaKH.Multiline = true;
            this.txt_MaKH.Name = "txt_MaKH";
            this.txt_MaKH.ReadOnly = true;
            this.txt_MaKH.Size = new System.Drawing.Size(189, 25);
            this.txt_MaKH.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã khách:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dtgv_KhachHang);
            this.panel2.Location = new System.Drawing.Point(1, 81);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(529, 338);
            this.panel2.TabIndex = 8;
            // 
            // dtgv_KhachHang
            // 
            this.dtgv_KhachHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_KhachHang.Location = new System.Drawing.Point(3, 2);
            this.dtgv_KhachHang.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_KhachHang.Name = "dtgv_KhachHang";
            this.dtgv_KhachHang.ReadOnly = true;
            this.dtgv_KhachHang.RowHeadersWidth = 62;
            this.dtgv_KhachHang.RowTemplate.Height = 28;
            this.dtgv_KhachHang.Size = new System.Drawing.Size(524, 334);
            this.dtgv_KhachHang.TabIndex = 0;
            this.dtgv_KhachHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_KhachHang_CellClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.btn_ViewKH);
            this.panel1.Controls.Add(this.btn_XoaKH);
            this.panel1.Controls.Add(this.btn_SuaKH);
            this.panel1.Controls.Add(this.btn_ThemKH);
            this.panel1.Location = new System.Drawing.Point(4, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(531, 81);
            this.panel1.TabIndex = 7;
            // 
            // btn_ViewKH
            // 
            this.btn_ViewKH.BackColor = System.Drawing.Color.Khaki;
            this.btn_ViewKH.FlatAppearance.BorderSize = 0;
            this.btn_ViewKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ViewKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ViewKH.Location = new System.Drawing.Point(392, 15);
            this.btn_ViewKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ViewKH.Name = "btn_ViewKH";
            this.btn_ViewKH.Size = new System.Drawing.Size(132, 63);
            this.btn_ViewKH.TabIndex = 3;
            this.btn_ViewKH.Text = "VIEW";
            this.btn_ViewKH.UseVisualStyleBackColor = false;
            this.btn_ViewKH.Click += new System.EventHandler(this.btn_ViewKH_Click);
            // 
            // btn_XoaKH
            // 
            this.btn_XoaKH.BackColor = System.Drawing.Color.Khaki;
            this.btn_XoaKH.FlatAppearance.BorderSize = 0;
            this.btn_XoaKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_XoaKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XoaKH.Image = global::ThaoTacForm.Properties.Resources.x_circle_regular_24;
            this.btn_XoaKH.Location = new System.Drawing.Point(262, 15);
            this.btn_XoaKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_XoaKH.Name = "btn_XoaKH";
            this.btn_XoaKH.Size = new System.Drawing.Size(124, 63);
            this.btn_XoaKH.TabIndex = 2;
            this.btn_XoaKH.Text = "XOÁ";
            this.btn_XoaKH.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_XoaKH.UseVisualStyleBackColor = false;
            this.btn_XoaKH.Click += new System.EventHandler(this.btn_XoaKH_Click);
            // 
            // btn_SuaKH
            // 
            this.btn_SuaKH.BackColor = System.Drawing.Color.Khaki;
            this.btn_SuaKH.FlatAppearance.BorderSize = 0;
            this.btn_SuaKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SuaKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SuaKH.Image = global::ThaoTacForm.Properties.Resources.edit_alt_regular_24;
            this.btn_SuaKH.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_SuaKH.Location = new System.Drawing.Point(132, 15);
            this.btn_SuaKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_SuaKH.Name = "btn_SuaKH";
            this.btn_SuaKH.Size = new System.Drawing.Size(124, 63);
            this.btn_SuaKH.TabIndex = 1;
            this.btn_SuaKH.Text = "SỬA";
            this.btn_SuaKH.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_SuaKH.UseVisualStyleBackColor = false;
            this.btn_SuaKH.Click += new System.EventHandler(this.btn_SuaKH_Click);
            // 
            // btn_ThemKH
            // 
            this.btn_ThemKH.BackColor = System.Drawing.Color.Khaki;
            this.btn_ThemKH.FlatAppearance.BorderSize = 0;
            this.btn_ThemKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThemKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemKH.Image = global::ThaoTacForm.Properties.Resources.plus_circle_regular_24;
            this.btn_ThemKH.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ThemKH.Location = new System.Drawing.Point(3, 15);
            this.btn_ThemKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ThemKH.Name = "btn_ThemKH";
            this.btn_ThemKH.Size = new System.Drawing.Size(124, 63);
            this.btn_ThemKH.TabIndex = 0;
            this.btn_ThemKH.Text = "THÊM";
            this.btn_ThemKH.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_ThemKH.UseVisualStyleBackColor = false;
            this.btn_ThemKH.Click += new System.EventHandler(this.btn_ThemKH_Click);
            // 
            // frm_KhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.ClientSize = new System.Drawing.Size(911, 430);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frm_KhachHang";
            this.Text = "frm_KhachHang";
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_KhachHang)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_TimKH;
        private System.Windows.Forms.TextBox txt_NameTimKH;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_TenKH;
        private System.Windows.Forms.TextBox txt_MaKH;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dtgv_KhachHang;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_ViewKH;
        private System.Windows.Forms.Button btn_XoaKH;
        private System.Windows.Forms.Button btn_SuaKH;
        private System.Windows.Forms.Button btn_ThemKH;
        private System.Windows.Forms.TextBox txt_DiaChi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_DienThoai;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rd_Nu;
        private System.Windows.Forms.RadioButton rd_Nam;
        private System.Windows.Forms.DateTimePicker dtp_NgaySinh;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_Tuoi;
    }
}