namespace ThaoTacForm
{
    partial class frm_SanPham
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.txt_DemSP = new System.Windows.Forms.TextBox();
            this.lb_DemSP = new System.Windows.Forms.Label();
            this.nr_Gia = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.cb_LoaiAo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_TenAo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_Id = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtgv_SanPham = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_View = new System.Windows.Forms.Button();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.btn_Them = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_Tim = new System.Windows.Forms.Button();
            this.txt_NameTim = new System.Windows.Forms.TextBox();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nr_Gia)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_SanPham)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.SeaShell;
            this.panel3.Controls.Add(this.txt_DemSP);
            this.panel3.Controls.Add(this.lb_DemSP);
            this.panel3.Controls.Add(this.nr_Gia);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.cb_LoaiAo);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.txt_TenAo);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.txt_Id);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(533, 85);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(378, 338);
            this.panel3.TabIndex = 5;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // txt_DemSP
            // 
            this.txt_DemSP.Location = new System.Drawing.Point(183, 297);
            this.txt_DemSP.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_DemSP.Multiline = true;
            this.txt_DemSP.Name = "txt_DemSP";
            this.txt_DemSP.Size = new System.Drawing.Size(51, 25);
            this.txt_DemSP.TabIndex = 9;
            // 
            // lb_DemSP
            // 
            this.lb_DemSP.AutoSize = true;
            this.lb_DemSP.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_DemSP.Location = new System.Drawing.Point(20, 298);
            this.lb_DemSP.Name = "lb_DemSP";
            this.lb_DemSP.Size = new System.Drawing.Size(164, 24);
            this.lb_DemSP.TabIndex = 8;
            this.lb_DemSP.Text = "Tổng sản phẩm:";
            this.lb_DemSP.Click += new System.EventHandler(this.lb_DemSP_Click);
            // 
            // nr_Gia
            // 
            this.nr_Gia.Location = new System.Drawing.Point(179, 188);
            this.nr_Gia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nr_Gia.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nr_Gia.Name = "nr_Gia";
            this.nr_Gia.Size = new System.Drawing.Size(188, 22);
            this.nr_Gia.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 188);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 24);
            this.label4.TabIndex = 6;
            this.label4.Text = "Giá:";
            // 
            // cb_LoaiAo
            // 
            this.cb_LoaiAo.FormattingEnabled = true;
            this.cb_LoaiAo.Location = new System.Drawing.Point(179, 126);
            this.cb_LoaiAo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_LoaiAo.Name = "cb_LoaiAo";
            this.cb_LoaiAo.Size = new System.Drawing.Size(189, 24);
            this.cb_LoaiAo.TabIndex = 5;
            this.cb_LoaiAo.SelectedIndexChanged += new System.EventHandler(this.cb_LoaiAo_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 24);
            this.label3.TabIndex = 4;
            this.label3.Text = "Thể loại:";
            // 
            // txt_TenAo
            // 
            this.txt_TenAo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_TenAo.Location = new System.Drawing.Point(179, 66);
            this.txt_TenAo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TenAo.Multiline = true;
            this.txt_TenAo.Name = "txt_TenAo";
            this.txt_TenAo.Size = new System.Drawing.Size(189, 25);
            this.txt_TenAo.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên sản phẩm:";
            // 
            // txt_Id
            // 
            this.txt_Id.Location = new System.Drawing.Point(179, 10);
            this.txt_Id.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_Id.Multiline = true;
            this.txt_Id.Name = "txt_Id";
            this.txt_Id.ReadOnly = true;
            this.txt_Id.Size = new System.Drawing.Size(189, 25);
            this.txt_Id.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dtgv_SanPham);
            this.panel2.Location = new System.Drawing.Point(2, 85);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(529, 338);
            this.panel2.TabIndex = 4;
            // 
            // dtgv_SanPham
            // 
            this.dtgv_SanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_SanPham.Location = new System.Drawing.Point(3, 2);
            this.dtgv_SanPham.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_SanPham.Name = "dtgv_SanPham";
            this.dtgv_SanPham.ReadOnly = true;
            this.dtgv_SanPham.RowHeadersWidth = 62;
            this.dtgv_SanPham.RowTemplate.Height = 28;
            this.dtgv_SanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dtgv_SanPham.Size = new System.Drawing.Size(524, 334);
            this.dtgv_SanPham.TabIndex = 0;
            this.dtgv_SanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_SanPham_CellClick);
            this.dtgv_SanPham.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_SanPham_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.btn_View);
            this.panel1.Controls.Add(this.btn_Xoa);
            this.panel1.Controls.Add(this.btn_Sua);
            this.panel1.Controls.Add(this.btn_Them);
            this.panel1.Location = new System.Drawing.Point(4, -1);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(526, 83);
            this.panel1.TabIndex = 3;
            // 
            // btn_View
            // 
            this.btn_View.BackColor = System.Drawing.Color.Khaki;
            this.btn_View.FlatAppearance.BorderSize = 0;
            this.btn_View.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_View.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_View.Location = new System.Drawing.Point(392, 18);
            this.btn_View.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_View.Name = "btn_View";
            this.btn_View.Size = new System.Drawing.Size(132, 63);
            this.btn_View.TabIndex = 3;
            this.btn_View.Text = "VIEW";
            this.btn_View.UseVisualStyleBackColor = false;
            this.btn_View.Click += new System.EventHandler(this.btn_View_Click);
            // 
            // btn_Xoa
            // 
            this.btn_Xoa.BackColor = System.Drawing.Color.Khaki;
            this.btn_Xoa.FlatAppearance.BorderSize = 0;
            this.btn_Xoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Xoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Xoa.Image = global::ThaoTacForm.Properties.Resources.x_circle_regular_24;
            this.btn_Xoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Xoa.Location = new System.Drawing.Point(262, 18);
            this.btn_Xoa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Xoa.Name = "btn_Xoa";
            this.btn_Xoa.Size = new System.Drawing.Size(124, 63);
            this.btn_Xoa.TabIndex = 2;
            this.btn_Xoa.Text = "XOÁ";
            this.btn_Xoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Xoa.UseVisualStyleBackColor = false;
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            // 
            // btn_Sua
            // 
            this.btn_Sua.BackColor = System.Drawing.Color.Khaki;
            this.btn_Sua.FlatAppearance.BorderSize = 0;
            this.btn_Sua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Sua.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Sua.Image = global::ThaoTacForm.Properties.Resources.edit_alt_regular_24;
            this.btn_Sua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Sua.Location = new System.Drawing.Point(132, 18);
            this.btn_Sua.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Sua.Name = "btn_Sua";
            this.btn_Sua.Size = new System.Drawing.Size(124, 63);
            this.btn_Sua.TabIndex = 1;
            this.btn_Sua.Text = "SỬA";
            this.btn_Sua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Sua.UseVisualStyleBackColor = false;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            // 
            // btn_Them
            // 
            this.btn_Them.BackColor = System.Drawing.Color.Khaki;
            this.btn_Them.FlatAppearance.BorderSize = 0;
            this.btn_Them.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Them.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Them.Image = global::ThaoTacForm.Properties.Resources.plus_circle_regular_24;
            this.btn_Them.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Them.Location = new System.Drawing.Point(3, 18);
            this.btn_Them.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(124, 63);
            this.btn_Them.TabIndex = 0;
            this.btn_Them.Text = "THÊM";
            this.btn_Them.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Them.UseVisualStyleBackColor = false;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.SeaShell;
            this.panel4.Controls.Add(this.btn_Tim);
            this.panel4.Controls.Add(this.txt_NameTim);
            this.panel4.Location = new System.Drawing.Point(533, -1);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(378, 83);
            this.panel4.TabIndex = 6;
            // 
            // btn_Tim
            // 
            this.btn_Tim.BackColor = System.Drawing.Color.Khaki;
            this.btn_Tim.FlatAppearance.BorderSize = 0;
            this.btn_Tim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Tim.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Tim.Image = global::ThaoTacForm.Properties.Resources.search_alt_2_regular_24;
            this.btn_Tim.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Tim.Location = new System.Drawing.Point(266, 17);
            this.btn_Tim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Tim.Name = "btn_Tim";
            this.btn_Tim.Size = new System.Drawing.Size(101, 54);
            this.btn_Tim.TabIndex = 4;
            this.btn_Tim.Text = "TÌM";
            this.btn_Tim.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Tim.UseVisualStyleBackColor = false;
            this.btn_Tim.Click += new System.EventHandler(this.btn_Tim_Click);
            // 
            // txt_NameTim
            // 
            this.txt_NameTim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_NameTim.Location = new System.Drawing.Point(70, 38);
            this.txt_NameTim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_NameTim.Multiline = true;
            this.txt_NameTim.Name = "txt_NameTim";
            this.txt_NameTim.Size = new System.Drawing.Size(177, 25);
            this.txt_NameTim.TabIndex = 4;
            // 
            // frm_SanPham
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
            this.Name = "frm_SanPham";
            this.Text = "frm_SanPham";
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nr_Gia)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_SanPham)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txt_TenAo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_Id;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dtgv_SanPham;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_View;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cb_LoaiAo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nr_Gia;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_Tim;
        private System.Windows.Forms.TextBox txt_NameTim;
        private System.Windows.Forms.TextBox txt_DemSP;
        private System.Windows.Forms.Label lb_DemSP;
    }
}