using DawnWinery.BUS;

namespace WinFormsApp1;

public partial class frmLogin : Form
{
    public frmLogin()
    {
        InitializeComponent();
        AcceptButton = btnLogin;
    }

    private void chkShow_CheckedChanged(object sender, EventArgs e)
    {
        txtPass.UseSystemPasswordChar = !chkShow.Checked;
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private readonly TaiKhoanBUS bus = new();

    private void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            var tk = bus.DangNhap(txtUser.Text, txtPass.Text);   // null nếu sai hoặc đã nghỉ việc
            if (tk == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu", "Dawn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Clear();
                txtPass.Focus();
                return;
            }

            Session.TenDangNhap = tk.TenDangNhap;
            Session.MaNV = tk.MaNV;        // hóa đơn, phiếu nhập sẽ ghi đúng người này
            Session.FullName = tk.HoTen;
            Session.Role = tk.VaiTro;      // "Quản lý" / "Thu Ngân" / "Phục vụ"

            var main = new frmMain();
            main.FormClosed += (_, _) => Close();
            Hide();
            main.Show();
        }
        catch (ArgumentException ex)       // BUS báo thiếu tên hoặc mật khẩu
        {
            MessageBox.Show(ex.Message, "Dawn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)               // thường là sai Data Source hoặc chưa chạy SQL Server
        {
            MessageBox.Show("Không kết nối được CSDL: " + ex.Message, "Dawn",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}