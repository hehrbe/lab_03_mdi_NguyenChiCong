using System;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using lab_03_mdi_NguyenChiCong.Models;
using Microsoft.EntityFrameworkCore;
using QuanLiSinhVien;

namespace lab_03_mdi_NguyenChiCong
{
    public partial class FormChinh : Form
    {
        private DataGridView dgvSinhVien;

        private Label lblTrangthai;
        private Label lblTongSo;

        public FormChinh()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.MdiChildActivate += FormChinh_MdiChildActivate;
            this.FormClosing += FormChinh_FormClosing;
        }

        private void MoFormKhongTrung<T>() where T : Form, new()
        {
            foreach (Form formCon in this.MdiChildren)
            {
                if (formCon is T)
                {
                    formCon.Activate();
                    return;
                }
            }

            T formMoi = new T
            {
                MdiParent = this
            };
            formMoi.Show();
        }

        private void quảnLíSInhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung<Form1>();
        }

        private void quanlykhoahoc_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung<Quản_lí_khóa_học>();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool KiemTraCoCuaSoDangMo()
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show(
                    "Chưa có cửa sổ nào để sắp xếp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return false;
            }
            return true;
        }

        private void sắpXếpTầngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void sắpXếpNgangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuSapXepDoc_Click(object sender, EventArgs e)
        {
            if (!KiemTraCoCuaSoDangMo()) return;
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.MdiChildren.Length == 0)
            {
                MessageBox.Show(
                    "Không có cửa sổ nào đang mở!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var ketQua = MessageBox.Show(
                $"Bạn có chắc muốn đóng tất cả {this.MdiChildren.Length} cửa sổ đang mở?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua == DialogResult.Yes)
            {
                foreach (Form formCon in this.MdiChildren.ToList())
                {
                    formCon.Close();
                }
            }
        }

        // ===================== Sự kiện MDI đặc trưng =====================
        private void FormChinh_MdiChildActivate(object? sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.Text = $"Hệ Thống Quản Lý — HUTECH | Đang xem: {this.ActiveMdiChild.Text}";
            }
            else
            {
                this.Text = "Hệ Thống Quản Lý — HUTECH";
            }
        }

        private void FormChinh_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (this.MdiChildren.Length > 0)
            {
                var ketQua = MessageBox.Show(
                    "Vẫn còn cửa sổ con đang mở. Bạn có chắc muốn thoát ứng dụng?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (ketQua == DialogResult.No)
                {   
                    e.Cancel = true;
                }
            }
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LamMoiForm();
            LayDanhSachSinhVien();
        }


        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QLSVDbContext();
                var SinhVienList = db.SinhVien.Include(sv => sv.khoa).ToList();
                dgvSinhVien.Rows.Clear();
                foreach (var sv in SinhVienList)
                {
                    dgvSinhVien.Rows.Add(sv.MaSV, sv.HoTen, sv.NgaySinh.ToShortDateString(), sv.GioiTinh, sv.khoa ?? "N/A");

                }
                lblTongSo?.Text = $"Tổng số sinh viên: {SinhVienList.Count}";
                lblTrangthai?.Text = "Danh sách sinh viên đã được tải thành công.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi tải danh sách sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblTrangthai?.Text = "Lỗi khi tải danh sách sinh viên.";
            }

        }

        private void LamMoiForm()
        {
               
        }

        private void LayDanhSachKhoa()
        {

        }
    }
}