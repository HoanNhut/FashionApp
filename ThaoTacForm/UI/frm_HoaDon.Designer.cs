namespace ThaoTacForm
{
    partial class frm_HoaDon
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
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_TimKH = new System.Windows.Forms.Button();
            this.txt_NameTimKH = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txt_Dem = new System.Windows.Forms.TextBox();
            this.lb_Dem = new System.Windows.Forms.Label();
            this.cb_KhachHang = new System.Windows.Forms.ComboBox();
            this.dtp_NgayLap = new System.Windows.Forms.DateTimePicker();
            this.dtp_NgayBan = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_SoHD = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtgv_HoaDon = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_ViewHD = new System.Windows.Forms.Button();
            this.btn_XoaHD = new System.Windows.Forms.Button();
            this.btn_SuaHD = new System.Windows.Forms.Button();
            this.btn_ThemHD = new System.Windows.Forms.Button();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_HoaDon)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Transparent;
            this.panel4.Controls.Add(this.btn_TimKH);
            this.panel4.Controls.Add(this.txt_NameTimKH);
            this.panel4.Location = new System.Drawing.Point(532, -1);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(414, 79);
            this.panel4.TabIndex = 14;
            // 
            // btn_TimKH
            // 
            this.btn_TimKH.BackColor = System.Drawing.Color.Khaki;
            this.btn_TimKH.FlatAppearance.BorderSize = 0;
            this.btn_TimKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TimKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKH.Image = global::ThaoTacForm.Properties.Resources.search_alt_2_regular_24;
            this.btn_TimKH.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TimKH.Location = new System.Drawing.Point(261, 10);
            this.btn_TimKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_TimKH.Name = "btn_TimKH";
            this.btn_TimKH.Size = new System.Drawing.Size(107, 57);
            this.btn_TimKH.TabIndex = 4;
            this.btn_TimKH.Text = "TÌM";
            this.btn_TimKH.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_TimKH.UseVisualStyleBackColor = false;
            this.btn_TimKH.Click += new System.EventHandler(this.btn_TimKH_Click);
            // 
            // txt_NameTimKH
            // 
            this.txt_NameTimKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_NameTimKH.Location = new System.Drawing.Point(70, 31);
            this.txt_NameTimKH.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_NameTimKH.Multiline = true;
            this.txt_NameTimKH.Name = "txt_NameTimKH";
            this.txt_NameTimKH.Size = new System.Drawing.Size(177, 25);
            this.txt_NameTimKH.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Controls.Add(this.txt_Dem);
            this.panel3.Controls.Add(this.lb_Dem);
            this.panel3.Controls.Add(this.cb_KhachHang);
            this.panel3.Controls.Add(this.dtp_NgayLap);
            this.panel3.Controls.Add(this.dtp_NgayBan);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.txt_SoHD);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(532, 75);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(414, 368);
            this.panel3.TabIndex = 13;
            // 
            // txt_Dem
            // 
            this.txt_Dem.Location = new System.Drawing.Point(216, 319);
            this.txt_Dem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_Dem.Multiline = true;
            this.txt_Dem.Name = "txt_Dem";
            this.txt_Dem.Size = new System.Drawing.Size(50, 25);
            this.txt_Dem.TabIndex = 16;
            this.txt_Dem.TextChanged += new System.EventHandler(this.txt_Dem_TextChanged);
            // 
            // lb_Dem
            // 
            this.lb_Dem.AutoSize = true;
            this.lb_Dem.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Dem.Location = new System.Drawing.Point(30, 317);
            this.lb_Dem.Name = "lb_Dem";
            this.lb_Dem.Size = new System.Drawing.Size(180, 24);
            this.lb_Dem.TabIndex = 15;
            this.lb_Dem.Text = "Tổng số hóa đơn:";
            this.lb_Dem.Click += new System.EventHandler(this.lb_Dem_Click);
            // 
            // cb_KhachHang
            // 
            this.cb_KhachHang.FormattingEnabled = true;
            this.cb_KhachHang.Location = new System.Drawing.Point(166, 188);
            this.cb_KhachHang.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_KhachHang.Name = "cb_KhachHang";
            this.cb_KhachHang.Size = new System.Drawing.Size(203, 24);
            this.cb_KhachHang.TabIndex = 14;
            // 
            // dtp_NgayLap
            // 
            this.dtp_NgayLap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_NgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_NgayLap.Location = new System.Drawing.Point(207, 65);
            this.dtp_NgayLap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtp_NgayLap.Name = "dtp_NgayLap";
            this.dtp_NgayLap.Size = new System.Drawing.Size(162, 26);
            this.dtp_NgayLap.TabIndex = 13;
            // 
            // dtp_NgayBan
            // 
            this.dtp_NgayBan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_NgayBan.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_NgayBan.Location = new System.Drawing.Point(207, 123);
            this.dtp_NgayBan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtp_NgayBan.Name = "dtp_NgayBan";
            this.dtp_NgayBan.Size = new System.Drawing.Size(162, 26);
            this.dtp_NgayBan.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(30, 188);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(130, 24);
            this.label6.TabIndex = 10;
            this.label6.Text = "Khách hàng:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(171, 24);
            this.label3.TabIndex = 4;
            this.label3.Text = "Ngày nhận hàng:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Ngày lập:";
            // 
            // txt_SoHD
            // 
            this.txt_SoHD.Location = new System.Drawing.Point(207, 10);
            this.txt_SoHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_SoHD.Multiline = true;
            this.txt_SoHD.Name = "txt_SoHD";
            this.txt_SoHD.Size = new System.Drawing.Size(162, 25);
            this.txt_SoHD.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Số hoá đơn:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dtgv_HoaDon);
            this.panel2.Location = new System.Drawing.Point(1, 81);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(529, 338);
            this.panel2.TabIndex = 12;
            // 
            // dtgv_HoaDon
            // 
            this.dtgv_HoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_HoaDon.Location = new System.Drawing.Point(3, 2);
            this.dtgv_HoaDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_HoaDon.Name = "dtgv_HoaDon";
            this.dtgv_HoaDon.ReadOnly = true;
            this.dtgv_HoaDon.RowHeadersWidth = 62;
            this.dtgv_HoaDon.RowTemplate.Height = 28;
            this.dtgv_HoaDon.Size = new System.Drawing.Size(524, 336);
            this.dtgv_HoaDon.TabIndex = 0;
            this.dtgv_HoaDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_HoaDon_CellClick);
            this.dtgv_HoaDon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_HoaDon_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.btn_ViewHD);
            this.panel1.Controls.Add(this.btn_XoaHD);
            this.panel1.Controls.Add(this.btn_SuaHD);
            this.panel1.Controls.Add(this.btn_ThemHD);
            this.panel1.Location = new System.Drawing.Point(4, -1);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(532, 79);
            this.panel1.TabIndex = 11;
            // 
            // btn_ViewHD
            // 
            this.btn_ViewHD.BackColor = System.Drawing.Color.Khaki;
            this.btn_ViewHD.FlatAppearance.BorderSize = 0;
            this.btn_ViewHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ViewHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ViewHD.Location = new System.Drawing.Point(392, 10);
            this.btn_ViewHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ViewHD.Name = "btn_ViewHD";
            this.btn_ViewHD.Size = new System.Drawing.Size(132, 63);
            this.btn_ViewHD.TabIndex = 3;
            this.btn_ViewHD.Text = "VIEW";
            this.btn_ViewHD.UseVisualStyleBackColor = false;
            this.btn_ViewHD.Click += new System.EventHandler(this.btn_ViewHD_Click);
            // 
            // btn_XoaHD
            // 
            this.btn_XoaHD.BackColor = System.Drawing.Color.Khaki;
            this.btn_XoaHD.FlatAppearance.BorderSize = 0;
            this.btn_XoaHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_XoaHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XoaHD.Image = global::ThaoTacForm.Properties.Resources.x_circle_regular_24;
            this.btn_XoaHD.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_XoaHD.Location = new System.Drawing.Point(262, 10);
            this.btn_XoaHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_XoaHD.Name = "btn_XoaHD";
            this.btn_XoaHD.Size = new System.Drawing.Size(124, 63);
            this.btn_XoaHD.TabIndex = 2;
            this.btn_XoaHD.Text = "XOÁ";
            this.btn_XoaHD.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_XoaHD.UseVisualStyleBackColor = false;
            this.btn_XoaHD.Click += new System.EventHandler(this.btn_XoaHD_Click);
            // 
            // btn_SuaHD
            // 
            this.btn_SuaHD.BackColor = System.Drawing.Color.Khaki;
            this.btn_SuaHD.FlatAppearance.BorderSize = 0;
            this.btn_SuaHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SuaHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SuaHD.Image = global::ThaoTacForm.Properties.Resources.edit_alt_regular_24;
            this.btn_SuaHD.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_SuaHD.Location = new System.Drawing.Point(132, 10);
            this.btn_SuaHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_SuaHD.Name = "btn_SuaHD";
            this.btn_SuaHD.Size = new System.Drawing.Size(124, 63);
            this.btn_SuaHD.TabIndex = 1;
            this.btn_SuaHD.Text = "SỬA";
            this.btn_SuaHD.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_SuaHD.UseVisualStyleBackColor = false;
            this.btn_SuaHD.Click += new System.EventHandler(this.btn_SuaHD_Click);
            // 
            // btn_ThemHD
            // 
            this.btn_ThemHD.BackColor = System.Drawing.Color.Khaki;
            this.btn_ThemHD.FlatAppearance.BorderSize = 0;
            this.btn_ThemHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThemHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemHD.Image = global::ThaoTacForm.Properties.Resources.plus_circle_regular_24;
            this.btn_ThemHD.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ThemHD.Location = new System.Drawing.Point(3, 10);
            this.btn_ThemHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ThemHD.Name = "btn_ThemHD";
            this.btn_ThemHD.Size = new System.Drawing.Size(124, 63);
            this.btn_ThemHD.TabIndex = 0;
            this.btn_ThemHD.Text = "THÊM";
            this.btn_ThemHD.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_ThemHD.UseVisualStyleBackColor = false;
            this.btn_ThemHD.Click += new System.EventHandler(this.btn_ThemHD_Click);
            // 
            // frm_HoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.ClientSize = new System.Drawing.Size(946, 443);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frm_HoaDon";
            this.Text = "frm_HoaDon";
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_HoaDon)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_TimKH;
        private System.Windows.Forms.TextBox txt_NameTimKH;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DateTimePicker dtp_NgayBan;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_SoHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dtgv_HoaDon;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_ViewHD;
        private System.Windows.Forms.Button btn_XoaHD;
        private System.Windows.Forms.Button btn_SuaHD;
        private System.Windows.Forms.Button btn_ThemHD;
        private System.Windows.Forms.ComboBox cb_KhachHang;
        private System.Windows.Forms.DateTimePicker dtp_NgayLap;
        private System.Windows.Forms.TextBox txt_Dem;
        private System.Windows.Forms.Label lb_Dem;
    }
}