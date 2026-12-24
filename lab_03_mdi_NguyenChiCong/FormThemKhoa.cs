using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace lab_03_mdi_NguyenChiCong
{
    public partial class FormThemKhoa : Form
    {
        public FormThemKhoa()
        {
            InitializeComponent();
        }

        public string? TenKhoaMoi { get; private set; }


        private void FormThemKhoa_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            TenKhoaMoi = txtTenKhoa.Text.Trim();
            if (string.IsNullOrEmpty(TenKhoaMoi))
            {
                MessageBox.Show("Tên khoa không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtTenKhoa_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
