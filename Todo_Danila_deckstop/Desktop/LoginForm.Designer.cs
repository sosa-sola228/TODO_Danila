#nullable enable

namespace TodoApp.Desktop;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;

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
        lblLogin = new Label();
        txtLogin = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnRegister = new Button();
        lblHint = new Label();
        SuspendLayout();
        // 
        // lblLogin
        // 
        lblLogin.AutoSize = true;
        lblLogin.Location = new Point(40, 38);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(44, 15);
        lblLogin.TabIndex = 0;
        lblLogin.Text = "Логин:";
        // 
        // txtLogin
        // 
        txtLogin.Location = new Point(120, 34);
        txtLogin.Name = "txtLogin";
        txtLogin.Size = new Size(200, 23);
        txtLogin.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(40, 78);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(52, 15);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Пароль:";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(120, 74);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(200, 23);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(120, 120);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(95, 30);
        btnLogin.TabIndex = 4;
        btnLogin.Text = "Войти";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnRegister
        // 
        btnRegister.Location = new Point(225, 120);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(95, 30);
        btnRegister.TabIndex = 5;
        btnRegister.Text = "Регистрация";
        btnRegister.UseVisualStyleBackColor = true;
        btnRegister.Click += btnRegister_Click;
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.ForeColor = SystemColors.GrayText;
        lblHint.Location = new Point(40, 178);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(202, 15);
        lblHint.TabIndex = 6;
        lblHint.Text = "Демо-доступ: demo / demo123";
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(380, 230);
        Controls.Add(lblHint);
        Controls.Add(btnRegister);
        Controls.Add(btnLogin);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtLogin);
        Controls.Add(lblLogin);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Вход";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblLogin = null!;
    private TextBox txtLogin = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Button btnRegister = null!;
    private Label lblHint = null!;
}
