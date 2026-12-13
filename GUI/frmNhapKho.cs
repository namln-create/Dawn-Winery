using DawnWinery.BUS;
using DawnWinery.DAL;
using DawnWinery.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class frmNhapKho : Form
    {
        private readonly SanPhamBUS bus = new();
        private readonly SanPhamDTO sanPham;

        public frmNhapKho() : this(new SanPhamDTO()) { }
        public frmNhapKho(SanPhamDTO sp)
        {
            InitializeComponent();
            sanPham = sp;
            lblSanPham.Text = $"{sp.MaSP} · {sp.TenSP}  (đang tồn: {sp.SoLuongTon})";
            nudGiaNhap.Value = Math.Min(sp.GiaNhap, nudGiaNhap.Maximum);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var pn = new PhieuNhapDTO
            {
                MaSP = sanPham.MaSP,
                MaNV = Session.MaNV,
                SoLuong = (int)nudSoLuong.Value,
                GiaNhap = nudGiaNhap.Value,
                GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim()
            };
            try
            {
                bus.NhapKho(pn);
                MessageBox.Show($"Đã nhập {pn.SoLuong} \"{sanPham.TenSP}\" vào kho.", "Dawn",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (TransactionRollbackException ex)
            {
                MessageBox.Show("Nhập kho thất bại, dữ liệu đã được khôi phục (Rollback).\n\n" + ex.Message,
                    "Transaction Rollback", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
