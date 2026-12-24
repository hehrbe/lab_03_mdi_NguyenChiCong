using lab_03_mdi_NguyenChiCong;
using lab_03_mdi_NguyenChiCong.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QuanLiSinhVien
{
    public partial class Form1 : Form
    {
        private readonly List<SinhVien> danhSachSV = new List<SinhVien>();
        private BindingList<SinhVien> bindingListSV = new BindingList<SinhVien>();

        private readonly string[] dsKhoa =
        {
            "Công nghệ thông tin",
            "Quản trị kinh doanh",
            "Kỹ thuật Công trình",
            "Ngôn ngữ Anh",
            "Dược"
        };

        private string? maSVDangChon = null;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CauHinhGiaoDien();
            CauHinhDataGridView();

            LamMoiFormNhap();
            CapNhatHienThi(danhSachSV);
        }

        private void CauHinhGiaoDien()
        {
            cboKhoa.Items.Clear();
            cboKhoa.Items.AddRange(dsKhoa);
            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;

            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTongSo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblThongKeKhoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            btnThem.Click += btnThem_Click;
            btnCapNhat.Click += btnCapNhat_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
        }

        private void CauHinhDataGridView()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.Columns.Clear();

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaSV",
                HeaderText = "Mã SV",
                DataPropertyName = nameof(SinhVien.MaSV),
                FillWeight = 15
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoTen",
                HeaderText = "Họ và Tên",
                DataPropertyName = nameof(SinhVien.HoTen),
                FillWeight = 25
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NgaySinh",
                HeaderText = "Ngày sinh",
                DataPropertyName = nameof(SinhVien.NgaySinh),
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" },
                FillWeight = 15
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GioiTinh",
                HeaderText = "Giới tính",
                DataPropertyName = nameof(SinhVien.GioiTinh),
                FillWeight = 12
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Khoa",
                HeaderText = "Khoa",
                DataPropertyName = nameof(SinhVien.khoa),
                FillWeight = 21
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DiemTB",
                HeaderText = "Điểm TB",
                DataPropertyName = nameof(SinhVien.DiemTBHienThi),
                FillWeight = 12
            });
        }



        private void CapNhatHienThi(IEnumerable<SinhVien> danhSachHienThi)
        {
            bindingListSV = new BindingList<SinhVien>(danhSachHienThi.ToList());
            dgvSinhVien.DataSource = bindingListSV;

            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";

            var thongKe = danhSachSV
                .GroupBy(sv => sv.khoa)
                .Select(g => $"{g.Key}: {g.Count()}");

            lblThongKeKhoa.Text = "Thống kê theo Khoa: " + string.Join(" | ", thongKe);
        }

        private bool ValidateDuLieu(bool kiemTraTrungMa, out double? diemTB)
        {
            diemTB = null;
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV))
            {
                MessageBox.Show("Mã SV không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (kiemTraTrungMa && danhSachSV.Any(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã SV đã tồn tại trong danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Họ và tên không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (cboKhoa.SelectedItem == null || string.IsNullOrWhiteSpace(cboKhoa.SelectedItem.ToString()))
            {
                MessageBox.Show("Vui lòng chọn Khoa hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return false;
            }

            string strDiem = txtDiemTB.Text.Trim();
            if (!string.IsNullOrEmpty(strDiem))
            {
                string normalized = strDiem.Replace(',', '.');
                if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) || d < 0 || d > 10)
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng 0 - 10!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }
                diemTB = d;
            }

            return true;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            txtMaSV.ReadOnly = false;
            maSVDangChon = null;

            if (!ValidateDuLieu(kiemTraTrungMa: true, out double? diemTB))
                return;

            danhSachSV.Add(new SinhVien
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNu.Checked ? "Nữ" : "Nam",
                khoa = cboKhoa.SelectedItem!.ToString()!,
                DiemTB = diemTB
            });

            ApDungTimKiem();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiFormNhap();
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSinhVien.Rows.Count)
                return;

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv)
                return;

            maSVDangChon = sv.MaSV;
            txtMaSV.Text = sv.MaSV;
            txtMaSV.ReadOnly = true;

            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNu.Checked = sv.GioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase);
            rdoNam.Checked = !rdoNu.Checked;

            int indexKhoa = cboKhoa.Items.IndexOf(sv.khoa);
            cboKhoa.SelectedIndex = indexKhoa >= 0 ? indexKhoa : 0;

            txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString("0.##") : string.Empty;
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maSVDangChon))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateDuLieu(kiemTraTrungMa: false, out double? diemTB))
                return;

            var svCanSua = danhSachSV.FirstOrDefault(sv => sv.MaSV == maSVDangChon);
            if (svCanSua == null)
                return;

            svCanSua.HoTen = txtHoTen.Text.Trim();
            svCanSua.NgaySinh = dtpNgaySinh.Value.Date;
            svCanSua.GioiTinh = rdoNu.Checked ? "Nữ" : "Nam";
            svCanSua.khoa = cboKhoa.SelectedItem!.ToString()!;
            svCanSua.DiemTB = diemTB;

            ApDungTimKiem();
            MessageBox.Show("Cập nhật thông tin sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not SinhVien svChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{svChon.HoTen}\" ({svChon.MaSV}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                danhSachSV.RemoveAll(sv => sv.MaSV == svChon.MaSV);
                ApDungTimKiem();
                LamMoiFormNhap();
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiFormNhap();
        }

        private void LamMoiFormNhap()
        {
            maSVDangChon = null;
            txtMaSV.Clear();
            txtMaSV.ReadOnly = false;
            txtHoTen.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            txtDiemTB.Clear();

            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;

            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            ApDungTimKiem();
        }

        private void ApDungTimKiem()
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                CapNhatHienThi(danhSachSV);
                return;
            }

            var ketQua = danhSachSV.Where(sv =>
                (!string.IsNullOrEmpty(sv.MaSV) && sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(sv.HoTen) && sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(sv.khoa) && sv.khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase))
            );

            CapNhatHienThi(ketQua);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormThemKhoa formThemKhoa = new FormThemKhoa();
            if (formThemKhoa.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var db = new QLSVDbContext();
                    db.Khoa.Add(new Khoa { TenKhoa = formThemKhoa.TenKhoaMoi! });
                    db.SaveChanges();
                    LayDanhSachKhoa();
                    MessageBox.Show("Thêm khoa mới thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LayDanhSachKhoa()
        {

        }
        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QLSVDbContext();
                var SinhVienList = db.SinhVien.Include(sv => sv.khoa).ToList();
                dgvSinhVien.DataSource = SinhVienList;
                lblTongSo.Text = $"Tổng số sinh viên: {SinhVienList.Count}";
                lblTrangThai.Text = "Lấy danh sách sinh viên thành công!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lấy danh sách sinh viên thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblTrangThai.Text = "Lấy danh sách sinh viên thất bại!";
            }
        }
    }
}
