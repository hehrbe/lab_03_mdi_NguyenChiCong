using lab_03_mdi_NguyenChiCong;
using lab_03_mdi_NguyenChiCong.Models;

namespace QuanLiSinhVien
{
    partial class Form1
    {
        private const string V = "Quản Lý Sinh Viên";
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpThongTin = new GroupBox();
            button1 = new Button();
            cboKhoa = new ComboBox();
            lblKhoa = new Label();
            txtDiemTB = new TextBox();
            lblDiemTB = new Label();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            lblGioiTinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblNgaySinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            txtMaSV = new TextBox();
            lblMaSV = new Label();
            btnThem = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            dgvSinhVien = new DataGridView();
            lblTongSo = new Label();
            lblThongKeKhoa = new Label();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(button1);
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTin.Location = new Point(20, 15);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(760, 155);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sinh viên";
            // 
            // button1
            // 
            button1.BackColor = Color.LimeGreen;
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(388, 112);
            button1.Name = "button1";
            button1.Size = new Size(112, 37);
            button1.TabIndex = 13;
            button1.Text = "+ THEM KHOA";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnThemKhoa;
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Font = new Font("Segoe UI", 9.5F);
            cboKhoa.Location = new Point(95, 112);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(270, 25);
            cboKhoa.TabIndex = 0;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 9.5F);
            lblKhoa.Location = new Point(20, 115);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(41, 17);
            lblKhoa.TabIndex = 1;
            lblKhoa.Text = "Khoa:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Font = new Font("Segoe UI", 9.5F);
            txtDiemTB.Location = new Point(545, 72);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(90, 24);
            txtDiemTB.TabIndex = 2;
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Font = new Font("Segoe UI", 9.5F);
            lblDiemTB.Location = new Point(475, 75);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(59, 17);
            lblDiemTB.TabIndex = 3;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Font = new Font("Segoe UI", 9.5F);
            rdoNu.Location = new Point(405, 73);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(44, 21);
            rdoNu.TabIndex = 4;
            rdoNu.Text = "Nữ";
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Font = new Font("Segoe UI", 9.5F);
            rdoNam.Location = new Point(340, 73);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(54, 21);
            rdoNam.TabIndex = 5;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9.5F);
            lblGioiTinh.Location = new Point(260, 75);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(59, 17);
            lblGioiTinh.TabIndex = 6;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Font = new Font("Segoe UI", 9.5F);
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(95, 72);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(140, 24);
            dtpNgaySinh.TabIndex = 7;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9.5F);
            lblNgaySinh.Location = new Point(20, 75);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(69, 17);
            lblNgaySinh.TabIndex = 8;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 9.5F);
            txtHoTen.Location = new Point(340, 32);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(250, 24);
            txtHoTen.TabIndex = 9;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9.5F);
            lblHoTen.Location = new Point(260, 35);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(67, 17);
            lblHoTen.TabIndex = 10;
            lblHoTen.Text = "Họ và tên:";
            // 
            // txtMaSV
            // 
            txtMaSV.Font = new Font("Segoe UI", 9.5F);
            txtMaSV.Location = new Point(95, 32);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(140, 24);
            txtMaSV.TabIndex = 11;
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Font = new Font("Segoe UI", 9.5F);
            lblMaSV.Location = new Point(20, 35);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(49, 17);
            lblMaSV.TabIndex = 12;
            lblMaSV.Text = "Mã SV:";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SeaGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(20, 185);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 38);
            btnThem.TabIndex = 8;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.DodgerBlue;
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(145, 185);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(110, 38);
            btnCapNhat.TabIndex = 7;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Crimson;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(270, 185);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(110, 38);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DimGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(395, 185);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 38);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTimKiem.Location = new Point(20, 240);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(70, 17);
            lblTimKiem.TabIndex = 4;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(95, 237);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(340, 24);
            txtTimKiem.TabIndex = 3;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.Location = new Point(20, 275);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.Size = new Size(760, 240);
            dgvSinhVien.TabIndex = 2;
            // 
            // lblTongSo
            // 
            lblTongSo.AutoSize = true;
            lblTongSo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTongSo.ForeColor = Color.DodgerBlue;
            lblTongSo.Location = new Point(20, 528);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(133, 17);
            lblTongSo.TabIndex = 1;
            lblTongSo.Text = "Tổng số sinh viên: 0";
            // 
            // lblThongKeKhoa
            // 
            lblThongKeKhoa.AutoSize = true;
            lblThongKeKhoa.Font = new Font("Segoe UI", 9F);
            lblThongKeKhoa.Location = new Point(180, 529);
            lblThongKeKhoa.Name = "lblThongKeKhoa";
            lblThongKeKhoa.Size = new Size(117, 15);
            lblThongKeKhoa.TabIndex = 0;
            lblThongKeKhoa.Text = "Thống kê theo Khoa:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 565);
            Controls.Add(lblThongKeKhoa);
            Controls.Add(lblTongSo);
            Controls.Add(dgvSinhVien);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThem);
            Controls.Add(grpThongTin);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Form1_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        private void btnThemKhoa(object sender, EventArgs e)
        {
            FormThemKhoa formThemKhoa = new FormThemKhoa();
            if (formThemKhoa.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var db = new QLSVDbContext();
                    db.Khoa.Add(new Khoa { TenKhoa = formThemKhoa.TenKhoaMoi });
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Đã xảy ra lỗi khi thêm khoa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.RadioButton rdoNam;
        private System.Windows.Forms.RadioButton rdoNu;
        private System.Windows.Forms.Label lblDiemTB;
        private System.Windows.Forms.TextBox txtDiemTB;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.Label lblThongKeKhoa;
        private System.Windows.Forms.Label lblTrangThai;

        private Button button1;
    }
}