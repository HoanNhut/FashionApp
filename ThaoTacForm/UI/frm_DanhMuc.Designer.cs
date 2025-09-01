namespace ThaoTacForm
{
    partial class frm_DanhMuc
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_View = new System.Windows.Forms.Button();
            this.btn_Xoa = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.btn_Them = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtgv_DanhMuc = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btn_TimDM = new System.Windows.Forms.Button();
            this.txt_TenDanhMuc = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_Id = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_DanhMuc)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_View);
            this.panel1.Controls.Add(this.btn_Xoa);
            this.panel1.Controls.Add(this.btn_Sua);
            this.panel1.Controls.Add(this.btn_Them);
            this.panel1.Location = new System.Drawing.Point(3, 2);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(526, 70);
            this.panel1.TabIndex = 0;
            // 
            // btn_View
            // 
            this.btn_View.BackColor = System.Drawing.Color.Khaki;
            this.btn_View.FlatAppearance.BorderSize = 0;
            this.btn_View.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_View.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_View.Location = new System.Drawing.Point(392, 2);
            this.btn_View.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_View.Name = "btn_View";
            this.btn_View.Size = new System.Drawing.Size(124, 63);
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
            this.btn_Xoa.Location = new System.Drawing.Point(262, 2);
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
            this.btn_Sua.Location = new System.Drawing.Point(132, 2);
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
            this.btn_Them.Location = new System.Drawing.Point(3, 2);
            this.btn_Them.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(124, 63);
            this.btn_Them.TabIndex = 0;
            this.btn_Them.Text = "THÊM";
            this.btn_Them.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Them.UseVisualStyleBackColor = false;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dtgv_DanhMuc);
            this.panel2.Location = new System.Drawing.Point(3, 74);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(526, 338);
            this.panel2.TabIndex = 1;
            // 
            // dtgv_DanhMuc
            // 
            this.dtgv_DanhMuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgv_DanhMuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_DanhMuc.Location = new System.Drawing.Point(3, 2);
            this.dtgv_DanhMuc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_DanhMuc.Name = "dtgv_DanhMuc";
            this.dtgv_DanhMuc.ReadOnly = true;
            this.dtgv_DanhMuc.RowHeadersWidth = 62;
            this.dtgv_DanhMuc.RowTemplate.Height = 28;
            this.dtgv_DanhMuc.Size = new System.Drawing.Size(521, 334);
            this.dtgv_DanhMuc.TabIndex = 0;
            this.dtgv_DanhMuc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_DanhMuc_CellClick);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btn_TimDM);
            this.panel3.Controls.Add(this.txt_TenDanhMuc);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.txt_Id);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(534, 77);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(370, 336);
            this.panel3.TabIndex = 2;
            // 
            // btn_TimDM
            // 
            this.btn_TimDM.BackColor = System.Drawing.Color.Khaki;
            this.btn_TimDM.FlatAppearance.BorderSize = 0;
            this.btn_TimDM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TimDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimDM.Image = global::ThaoTacForm.Properties.Resources.search_alt_2_regular_24;
            this.btn_TimDM.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_TimDM.Location = new System.Drawing.Point(247, 171);
            this.btn_TimDM.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_TimDM.Name = "btn_TimDM";
            this.btn_TimDM.Size = new System.Drawing.Size(107, 57);
            this.btn_TimDM.TabIndex = 5;
            this.btn_TimDM.Text = "TÌM";
            this.btn_TimDM.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_TimDM.UseVisualStyleBackColor = false;
            this.btn_TimDM.Click += new System.EventHandler(this.btn_TimDM_Click);
            // 
            // txt_TenDanhMuc
            // 
            this.txt_TenDanhMuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_TenDanhMuc.Location = new System.Drawing.Point(172, 110);
            this.txt_TenDanhMuc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_TenDanhMuc.Multiline = true;
            this.txt_TenDanhMuc.Name = "txt_TenDanhMuc";
            this.txt_TenDanhMuc.Size = new System.Drawing.Size(196, 30);
            this.txt_TenDanhMuc.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(152, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên danh mục:";
            // 
            // txt_Id
            // 
            this.txt_Id.Location = new System.Drawing.Point(172, 31);
            this.txt_Id.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_Id.Multiline = true;
            this.txt_Id.Name = "txt_Id";
            this.txt_Id.ReadOnly = true;
            this.txt_Id.Size = new System.Drawing.Size(196, 30);
            this.txt_Id.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID:";
            // 
            // frm_DanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.ClientSize = new System.Drawing.Size(911, 414);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frm_DanhMuc";
            this.Text = "frm_DanhMuc";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_DanhMuc)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_View;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dtgv_DanhMuc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_TenDanhMuc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_Id;
        private System.Windows.Forms.Button btn_TimDM;
    }
}