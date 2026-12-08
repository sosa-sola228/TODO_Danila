using TodoApp.Application.Services;

namespace TodoApp.Desktop;

public partial class RegisterForm : Form
{
    private readonly AuthService? _authService;

    public RegisterForm()
    {
        InitializeComponent();
    }

    public RegisterForm(AuthService authService) : this()
    {
        _authService = authService;
    }

    public string RegisteredLogin { get; private set; } = string.Empty;

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (_authService is null)
        {
            return;
        }

        if (txtPassword.Text != txtRepeat.Text)
        {
            MessageBox.Show("Пароли не совпадают.", "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtRepeat.SelectAll();
            txtRepeat.Focus();
            return;
        }

        try
        {
            var user = _authService.Register(txtLogin.Text, txtPassword.Text);
            RegisteredLogin = user.Login;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
