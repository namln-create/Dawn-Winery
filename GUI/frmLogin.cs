namespace WinFormsApp1;

public partial class frmLogin : Form
{
    public frmLogin()
    {
        InitializeComponent();
        cboRole.SelectedIndex = 0;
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

    private void btnLogin_Click(object sender, EventArgs e)
    {
        if (txtUser.Text.Trim() == "" || txtPass.Text == "")
        {
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Dawn");
            return;
        }

        if (txtUser.Text.Trim() != "admin" || txtPass.Text != "123456")
        {
            MessageBox.Show("Sai tài khoản hoặc mật khẩu", "Dawn");
            return;
        }

        Session.FullName = "Quản lý";
        Session.Role = cboRole.Text;

        var main = new frmMain();
        main.FormClosed += (_, _) => Close();
        Hide();
        main.Show();
    }
}