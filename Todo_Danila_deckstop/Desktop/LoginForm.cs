using TodoApp.Application.Services;
using TodoApp.Domain.Entities;

namespace TodoApp.Desktop;

public partial class LoginForm : Form
{
    private readonly AuthService? _authService;

    public LoginForm()
    {
        InitializeComponent();
    }

    public LoginForm(AuthService authService) : this()
    {
        _authService = authService;
    }

    public User? LoggedInUser { get; private set; }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        if (_authService is null)
        {
            return;
        }

        try
        {
            UseWaitCursor = true;
            LoggedInUser = _authService.Login(txtLogin.Text, txtPassword.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.SelectAll();
            txtPassword.Focus();
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        if (_authService is null)
        {
            return;
        }

        using var registerForm = new RegisterForm(_authService);

        if (registerForm.ShowDialog(this) == DialogResult.OK)
        {
            txtLogin.Text = registerForm.RegisteredLogin;
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
