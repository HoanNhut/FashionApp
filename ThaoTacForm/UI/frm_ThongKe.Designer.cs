namespace ThaoTacForm
{
    partial class frm_ThongKe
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_SuaTK = new System.Windows.Forms.Button();
            this.btn_XoaTK = new System.Windows.Forms.Button();
            this.btn_ThemTK = new System.Windows.Forms.Button();
            this.nr_SoLuong = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cb_MaSP = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cb_SoHoaDon = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_XuatHD = new System.Windows.Forms.Button();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.btn_ThongKe = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtgv_ThongKe = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nr_SoLuong)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_ThongKe)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_ID);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.btn_SuaTK);
            this.groupBox1.Controls.Add(this.btn_XoaTK);
            this.groupBox1.Controls.Add(this.btn_ThemTK);
            this.groupBox1.Controls.Add(this.nr_SoLuong);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cb_MaSP);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cb_SoHoaDon);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(11, 1);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(504, 178);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chi tiết hoá đơn";
            // 
            // txt_ID
            // 
            this.txt_ID.Location = new System.Drawing.Point(143, 20);
            this.txt_ID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.ReadOnly = true;
            this.txt_ID.Size = new System.Drawing.Size(117, 22);
            this.txt_ID.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(27, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "ID:";
            // 
            // btn_SuaTK
            // 
            this.btn_SuaTK.BackColor = System.Drawing.Color.Khaki;
            this.btn_SuaTK.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_SuaTK.FlatAppearance.BorderSize = 0;
            this.btn_SuaTK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SuaTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SuaTK.Location = new System.Drawing.Point(353, 131);
            this.btn_SuaTK.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_SuaTK.Name = "btn_SuaTK";
            this.btn_SuaTK.Size = new System.Drawing.Size(117, 32);
            this.btn_SuaTK.TabIndex = 8;
            this.btn_SuaTK.Text = "SỬA";
            this.btn_SuaTK.UseVisualStyleBackColor = false;
            this.btn_SuaTK.Click += new System.EventHandler(this.btn_SuaTK_Click);
            // 
            // btn_XoaTK
            // 
            this.btn_XoaTK.BackColor = System.Drawing.Color.Khaki;
            this.btn_XoaTK.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_XoaTK.FlatAppearance.BorderSize = 0;
            this.btn_XoaTK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_XoaTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XoaTK.Location = new System.Drawing.Point(353, 79);
            this.btn_XoaTK.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_XoaTK.Name = "btn_XoaTK";
            this.btn_XoaTK.Size = new System.Drawing.Size(117, 32);
            this.btn_XoaTK.TabIndex = 7;
            this.btn_XoaTK.Text = "XOÁ";
            this.btn_XoaTK.UseVisualStyleBackColor = false;
            this.btn_XoaTK.Click += new System.EventHandler(this.btn_XoaTK_Click);
            // 
            // btn_ThemTK
            // 
            this.btn_ThemTK.BackColor = System.Drawing.Color.Khaki;
            this.btn_ThemTK.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_ThemTK.FlatAppearance.BorderSize = 0;
            this.btn_ThemTK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThemTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThemTK.Location = new System.Drawing.Point(353, 28);
            this.btn_ThemTK.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ThemTK.Name = "btn_ThemTK";
            this.btn_ThemTK.Size = new System.Drawing.Size(117, 32);
            this.btn_ThemTK.TabIndex = 6;
            this.btn_ThemTK.Text = "THÊM";
            this.btn_ThemTK.UseVisualStyleBackColor = false;
            this.btn_ThemTK.Click += new System.EventHandler(this.btn_ThemTK_Click);
            // 
            // nr_SoLuong
            // 
            this.nr_SoLuong.Location = new System.Drawing.Point(143, 138);
            this.nr_SoLuong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nr_SoLuong.Name = "nr_SoLuong";
            this.nr_SoLuong.Size = new System.Drawing.Size(107, 22);
            this.nr_SoLuong.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Số lượng:";
            // 
            // cb_MaSP
            // 
            this.cb_MaSP.FormattingEnabled = true;
            this.cb_MaSP.Location = new System.Drawing.Point(143, 99);
            this.cb_MaSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_MaSP.Name = "cb_MaSP";
            this.cb_MaSP.Size = new System.Drawing.Size(177, 24);
            this.cb_MaSP.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên Sản phẩm:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Số hoá đơn:";
            // 
            // cb_SoHoaDon
            // 
            this.cb_SoHoaDon.FormattingEnabled = true;
            this.cb_SoHoaDon.Location = new System.Drawing.Point(143, 55);
            this.cb_SoHoaDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_SoHoaDon.Name = "cb_SoHoaDon";
            this.cb_SoHoaDon.Size = new System.Drawing.Size(117, 24);
            this.cb_SoHoaDon.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_XuatHD);
            this.groupBox2.Controls.Add(this.btn_Reset);
            this.groupBox2.Controls.Add(this.btn_ThongKe);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(520, 1);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(388, 178);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thống kê";
            // 
            // btn_XuatHD
            // 
            this.btn_XuatHD.BackColor = System.Drawing.Color.Khaki;
            this.btn_XuatHD.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_XuatHD.FlatAppearance.BorderSize = 0;
            this.btn_XuatHD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_XuatHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XuatHD.Location = new System.Drawing.Point(40, 118);
            this.btn_XuatHD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_XuatHD.Name = "btn_XuatHD";
            this.btn_XuatHD.Size = new System.Drawing.Size(310, 37);
            this.btn_XuatHD.TabIndex = 11;
            this.btn_XuatHD.Text = "XUẤT HÓA ĐƠN FILE CSV";
            this.btn_XuatHD.UseVisualStyleBackColor = false;
            this.btn_XuatHD.Click += new System.EventHandler(this.btn_XuatHD_Click);
            // 
            // btn_Reset
            // 
            this.btn_Reset.BackColor = System.Drawing.Color.Khaki;
            this.btn_Reset.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_Reset.FlatAppearance.BorderSize = 0;
            this.btn_Reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Reset.Location = new System.Drawing.Point(227, 54);
            this.btn_Reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(123, 43);
            this.btn_Reset.TabIndex = 10;
            this.btn_Reset.Text = "RESET";
            this.btn_Reset.UseVisualStyleBackColor = false;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // btn_ThongKe
            // 
            this.btn_ThongKe.BackColor = System.Drawing.Color.Khaki;
            this.btn_ThongKe.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_ThongKe.FlatAppearance.BorderSize = 0;
            this.btn_ThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ThongKe.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThongKe.Location = new System.Drawing.Point(40, 54);
            this.btn_ThongKe.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ThongKe.Name = "btn_ThongKe";
            this.btn_ThongKe.Size = new System.Drawing.Size(123, 43);
            this.btn_ThongKe.TabIndex = 9;
            this.btn_ThongKe.Text = "THỐNG KÊ";
            this.btn_ThongKe.UseVisualStyleBackColor = false;
            this.btn_ThongKe.Click += new System.EventHandler(this.btn_ThongKe_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dtgv_ThongKe);
            this.panel1.Location = new System.Drawing.Point(8, 183);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(900, 246);
            this.panel1.TabIndex = 2;
            // 
            // dtgv_ThongKe
            // 
            this.dtgv_ThongKe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgv_ThongKe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_ThongKe.Location = new System.Drawing.Point(3, 2);
            this.dtgv_ThongKe.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_ThongKe.Name = "dtgv_ThongKe";
            this.dtgv_ThongKe.ReadOnly = true;
            this.dtgv_ThongKe.RowHeadersWidth = 62;
            this.dtgv_ThongKe.RowTemplate.Height = 28;
            this.dtgv_ThongKe.Size = new System.Drawing.Size(894, 241);
            this.dtgv_ThongKe.TabIndex = 0;
            this.dtgv_ThongKe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_ThongKe_CellClick);
            // 
            // frm_ThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.ClientSize = new System.Drawing.Size(911, 430);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frm_ThongKe";
            this.Text = "frm_ThongKe";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nr_SoLuong)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_ThongKe)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dtgv_ThongKe;
        private System.Windows.Forms.NumericUpDown nr_SoLuong;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cb_MaSP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cb_SoHoaDon;
        private System.Windows.Forms.Button btn_SuaTK;
        private System.Windows.Forms.Button btn_XoaTK;
        private System.Windows.Forms.Button btn_ThemTK;
        private System.Windows.Forms.Button btn_ThongKe;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Button btn_Reset;
        private System.Windows.Forms.Button btn_XuatHD;
    }
}