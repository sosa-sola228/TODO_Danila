#nullable enable

namespace TodoApp.Desktop;

partial class RegisterForm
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
        lblRepeat = new Label();
        txtRepeat = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        lblHint = new Label();
        SuspendLayout();
        // 
        // lblLogin
        // 
        lblLogin.AutoSize = true;
        lblLogin.Location = new Point(40, 30);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(44, 15);
        lblLogin.TabIndex = 0;
        lblLogin.Text = "Логин:";
        // 
        // txtLogin
        // 
        txtLogin.Location = new Point(160, 26);
        txtLogin.Name = "txtLogin";
        txtLogin.Size = new Size(200, 23);
        txtLogin.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(40, 70);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(52, 15);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Пароль:";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(160, 66);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(200, 23);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblRepeat
        // 
        lblRepeat.AutoSize = true;
        lblRepeat.Location = new Point(40, 110);
        lblRepeat.Name = "lblRepeat";
        lblRepeat.Size = new Size(114, 15);
        lblRepeat.TabIndex = 4;
        lblRepeat.Text = "Повторите пароль:";
        // 
        // txtRepeat
        // 
        txtRepeat.Location = new Point(160, 106);
        txtRepeat.Name = "txtRepeat";
        txtRepeat.Size = new Size(200, 23);
        txtRepeat.TabIndex = 5;
        txtRepeat.UseSystemPasswordChar = true;
        // 
        // btnSave
        // 
        btnSave.Location = new Point(160, 155);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(150, 30);
        btnSave.TabIndex = 6;
        btnSave.Text = "Зарегистрироваться";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(320, 155);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(80, 30);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.ForeColor = SystemColors.GrayText;
        lblHint.Location = new Point(40, 205);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(232, 15);
        lblHint.TabIndex = 8;
        lblHint.Text = "Логин от 3 символов, пароль — от 6";
        // 
        // RegisterForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(440, 250);
        Controls.Add(lblHint);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(txtRepeat);
        Controls.Add(lblRepeat);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtLogin);
        Controls.Add(lblLogin);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Регистрация";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblLogin = null!;
    private TextBox txtLogin = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblRepeat = null!;
    private TextBox txtRepeat = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
    private Label lblHint = null!;
}
