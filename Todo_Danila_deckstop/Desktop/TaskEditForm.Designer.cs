#nullable enable

namespace TodoApp.Desktop;

partial class TaskEditForm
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
        lblHeader = new Label();
        txtHeader = new TextBox();
        lblBody = new Label();
        txtBody = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();
        // 
        // lblHeader
        // 
        lblHeader.AutoSize = true;
        lblHeader.Location = new Point(20, 20);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(62, 15);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Название:";
        // 
        // txtHeader
        // 
        txtHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtHeader.Location = new Point(20, 42);
        txtHeader.MaxLength = 100;
        txtHeader.Name = "txtHeader";
        txtHeader.Size = new Size(480, 23);
        txtHeader.TabIndex = 1;
        // 
        // lblBody
        // 
        lblBody.AutoSize = true;
        lblBody.Location = new Point(20, 80);
        lblBody.Name = "lblBody";
        lblBody.Size = new Size(65, 15);
        lblBody.TabIndex = 2;
        lblBody.Text = "Описание:";
        // 
        // txtBody
        // 
        txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtBody.Location = new Point(20, 102);
        txtBody.MaxLength = 2000;
        txtBody.Multiline = true;
        txtBody.Name = "txtBody";
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.Size = new Size(480, 150);
        txtBody.TabIndex = 3;
        // 
        // btnSave
        // 
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSave.Location = new Point(290, 275);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(100, 30);
        btnSave.TabIndex = 4;
        btnSave.Text = "Сохранить";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.Location = new Point(400, 275);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(100, 30);
        btnCancel.TabIndex = 5;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // TaskEditForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 325);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(txtBody);
        Controls.Add(lblBody);
        Controls.Add(txtHeader);
        Controls.Add(lblHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TaskEditForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Задача";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblHeader = null!;
    private TextBox txtHeader = null!;
    private Label lblBody = null!;
    private TextBox txtBody = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
}
