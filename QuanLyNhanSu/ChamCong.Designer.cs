namespace QuanLyNhanSu
{
    partial class ChamCong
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel2 = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            cboTrangThai = new ComboBox();
            dtpGioRa = new DateTimePicker();
            dtpGioVao = new DateTimePicker();
            dtpNgayChamCong = new DateTimePicker();
            txtTenNV = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cboMaNV = new ComboBox();
            groupBox4 = new GroupBox();
            btnChotCong = new Button();
            btnLoc = new Button();
            numNam = new NumericUpDown();
            cboThang = new ComboBox();
            label9 = new Label();
            label8 = new Label();
            panel1 = new Panel();
            btnXuatExcel = new Button();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            panel3 = new Panel();
            dgvChamCong = new DataGridView();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChamCong).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(label1);
            panel2.Controls.Add(groupBox1);
            panel2.Controls.Add(groupBox4);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1228, 304);
            panel2.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, -48);
            label1.Name = "label1";
            label1.Size = new Size(145, 25);
            label1.TabIndex = 12;
            label1.Text = "Bảng chấm công";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboTrangThai);
            groupBox1.Controls.Add(dtpGioRa);
            groupBox1.Controls.Add(dtpGioVao);
            groupBox1.Controls.Add(dtpNgayChamCong);
            groupBox1.Controls.Add(txtTenNV);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboMaNV);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(783, 304);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // cboTrangThai
            // 
            cboTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Đi làm", "Nghỉ phép", "Đi trễ", "Không phép", "Làm nửa ngày" });
            cboTrangThai.Location = new Point(152, 144);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(248, 33);
            cboTrangThai.TabIndex = 11;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            // 
            // dtpGioRa
            // 
            dtpGioRa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            dtpGioRa.Format = DateTimePickerFormat.Time;
            dtpGioRa.Location = new Point(558, 95);
            dtpGioRa.Name = "dtpGioRa";
            dtpGioRa.ShowUpDown = true;
            dtpGioRa.Size = new Size(158, 31);
            dtpGioRa.TabIndex = 10;
            // 
            // dtpGioVao
            // 
            dtpGioVao.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            dtpGioVao.Format = DateTimePickerFormat.Time;
            dtpGioVao.Location = new Point(558, 43);
            dtpGioVao.Name = "dtpGioVao";
            dtpGioVao.ShowUpDown = true;
            dtpGioVao.Size = new Size(158, 31);
            dtpGioVao.TabIndex = 9;
            // 
            // dtpNgayChamCong
            // 
            dtpNgayChamCong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            dtpNgayChamCong.Format = DateTimePickerFormat.Short;
            dtpNgayChamCong.Location = new Point(181, 193);
            dtpNgayChamCong.Name = "dtpNgayChamCong";
            dtpNgayChamCong.Size = new Size(246, 31);
            dtpNgayChamCong.TabIndex = 8;
            // 
            // txtTenNV
            // 
            txtTenNV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            txtTenNV.Location = new Point(152, 97);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(217, 31);
            txtTenNV.TabIndex = 7;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label7.AutoSize = true;
            label7.Location = new Point(28, 149);
            label7.Name = "label7";
            label7.Size = new Size(89, 25);
            label7.TabIndex = 6;
            label7.Text = "Trạng thái";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label6.AutoSize = true;
            label6.Location = new Point(465, 95);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 5;
            label6.Text = "Giờ ra";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label5.AutoSize = true;
            label5.Location = new Point(458, 49);
            label5.Name = "label5";
            label5.Size = new Size(73, 25);
            label5.TabIndex = 4;
            label5.Text = "Giờ vào";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label4.AutoSize = true;
            label4.Location = new Point(28, 199);
            label4.Name = "label4";
            label4.Size = new Size(147, 25);
            label4.TabIndex = 3;
            label4.Text = "Ngày chấm công";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label3.AutoSize = true;
            label3.Location = new Point(28, 99);
            label3.Name = "label3";
            label3.Size = new Size(119, 25);
            label3.TabIndex = 2;
            label3.Text = "Tên nhân viên";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label2.AutoSize = true;
            label2.Location = new Point(28, 49);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 1;
            label2.Text = "Mã nhân viên";
            // 
            // cboMaNV
            // 
            cboMaNV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            cboMaNV.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboMaNV.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboMaNV.FormattingEnabled = true;
            cboMaNV.Location = new Point(152, 48);
            cboMaNV.Name = "cboMaNV";
            cboMaNV.Size = new Size(217, 33);
            cboMaNV.TabIndex = 0;
            cboMaNV.SelectedIndexChanged += cboMaNV_SelectedIndexChanged;
            cboMaNV.TextChanged += cboMaNV_TextChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnChotCong);
            groupBox4.Controls.Add(btnLoc);
            groupBox4.Controls.Add(numNam);
            groupBox4.Controls.Add(cboThang);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(label8);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(783, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(445, 304);
            groupBox4.TabIndex = 13;
            groupBox4.TabStop = false;
            groupBox4.Text = "groupBox4";
            // 
            // btnChotCong
            // 
            btnChotCong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnChotCong.Location = new Point(76, 194);
            btnChotCong.Name = "btnChotCong";
            btnChotCong.Size = new Size(112, 34);
            btnChotCong.TabIndex = 5;
            btnChotCong.Text = "Chốt công";
            btnChotCong.UseVisualStyleBackColor = true;
            // 
            // btnLoc
            // 
            btnLoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnLoc.Location = new Point(76, 149);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(112, 34);
            btnLoc.TabIndex = 4;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // numNam
            // 
            numNam.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            numNam.Location = new Point(121, 98);
            numNam.Name = "numNam";
            numNam.Size = new Size(115, 31);
            numNam.TabIndex = 3;
            // 
            // cboThang
            // 
            cboThang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            cboThang.FormattingEnabled = true;
            cboThang.Location = new Point(121, 41);
            cboThang.Name = "cboThang";
            cboThang.Size = new Size(115, 33);
            cboThang.TabIndex = 2;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label9.AutoSize = true;
            label9.Location = new Point(36, 103);
            label9.Name = "label9";
            label9.Size = new Size(50, 25);
            label9.TabIndex = 1;
            label9.Text = "Năm";
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label8.AutoSize = true;
            label8.Location = new Point(36, 46);
            label8.Name = "label8";
            label8.Size = new Size(61, 25);
            label8.TabIndex = 0;
            label8.Text = "Tháng";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnXuatExcel);
            panel1.Controls.Add(btnLamMoi);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnThem);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 304);
            panel1.Name = "panel1";
            panel1.Size = new Size(1228, 55);
            panel1.TabIndex = 12;
            panel1.Paint += panel1_Paint;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.None;
            btnXuatExcel.Cursor = Cursors.IBeam;
            btnXuatExcel.Location = new Point(914, 10);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(112, 34);
            btnXuatExcel.TabIndex = 13;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.None;
            btnLamMoi.Cursor = Cursors.IBeam;
            btnLamMoi.Location = new Point(736, 10);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 34);
            btnLamMoi.TabIndex = 12;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.None;
            btnXoa.Cursor = Cursors.IBeam;
            btnXoa.Location = new Point(558, 10);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.None;
            btnSua.Cursor = Cursors.IBeam;
            btnSua.Location = new Point(380, 10);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 10;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.None;
            btnThem.Cursor = Cursors.IBeam;
            btnThem.Location = new Point(202, 10);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvChamCong);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 359);
            panel3.Name = "panel3";
            panel3.Size = new Size(1228, 443);
            panel3.TabIndex = 13;
            // 
            // dgvChamCong
            // 
            dgvChamCong.BorderStyle = BorderStyle.Fixed3D;
            dgvChamCong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChamCong.Dock = DockStyle.Fill;
            dgvChamCong.Location = new Point(0, 0);
            dgvChamCong.Name = "dgvChamCong";
            dgvChamCong.RowHeadersWidth = 62;
            dgvChamCong.Size = new Size(1228, 443);
            dgvChamCong.TabIndex = 0;
            dgvChamCong.CellClick += dgvChamCong_CellClick;
            dgvChamCong.DataBindingComplete += dgvChamCong_DataBindingComplete;
            // 
            // ChamCong
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "ChamCong";
            Size = new Size(1228, 802);
            Load += ChamCong_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChamCong).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Label label1;
        private GroupBox groupBox1;
        private ComboBox cboTrangThai;
        private DateTimePicker dtpGioRa;
        private DateTimePicker dtpGioVao;
        private DateTimePicker dtpNgayChamCong;
        private TextBox txtTenNV;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cboMaNV;
        private GroupBox groupBox4;
        private Button btnChotCong;
        private Button btnLoc;
        private NumericUpDown numNam;
        private ComboBox cboThang;
        private Label label9;
        private Label label8;
        private Panel panel1;
        private Button btnXuatExcel;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Panel panel3;
        private DataGridView dgvChamCong;
    }
}
