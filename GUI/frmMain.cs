namespace WinFormsApp1;

public partial class frmMain : Form
{
    private Form current;      // form con đang hiển thị
    private Button activeBtn;  // nút menu đang được chọn

    public frmMain()
    {
        InitializeComponent();

        // Chỉ Quản lý mới thấy mục Nhân viên
        btnNhanVien.Visible = Session.Role == "Quản lý";

        // Mở Trang chủ ngay khi form hiện lên
        Load += (_, _) => btnTrangChu.PerformClick();
    }

    // Nhúng một form con vào pnlContent
    private void OpenChild(Form f, Button btn)
    {
        current?.Close();
        current = f;

        f.TopLevel = false;
        f.FormBorderStyle = FormBorderStyle.None;
        f.Dock = DockStyle.Fill;

        pnlContent.Controls.Clear();
        pnlContent.Controls.Add(f);
        f.Show();

        if (activeBtn != null) activeBtn.BackColor = Theme.Maroon;
        btn.BackColor = Theme.MaroonLight;
        activeBtn = btn;
    }

    private void btnTrangChu_Click(object sender, EventArgs e)
    {
        try
        {
            OpenChild(new frmTongQuan(), btnTrangChu);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "Lỗi mở Tổng quan");
        }
    }

    private void btnDatBan_Click(object sender, EventArgs e)
    {
        OpenChild(new frmDatBan(), btnDatBan);
    }

    private void btnGoiMon_Click(object sender, EventArgs e)
    {
        OpenChild(new frmGoiMon(), btnGoiMon);
    }

    private void btnKho_Click(object sender, EventArgs e)
    {
        OpenChild(new frmKho(), btnKho);
    }

    private void btnNhanVien_Click(object sender, EventArgs e)
    {
        OpenChild(new frmNhanVien(), btnNhanVien);
    }

    private void btnDangXuat_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Dawn",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            Application.Restart();
        }
    }
}