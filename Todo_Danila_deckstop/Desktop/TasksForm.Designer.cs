#nullable enable

namespace TodoApp.Desktop;

partial class TasksForm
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
        lblTitle = new Label();
        lblUser = new Label();
        btnLogout = new Button();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblFilter = new Label();
        cmbFilter = new ComboBox();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        gridTasks = new DataGridView();
        colDone = new DataGridViewCheckBoxColumn();
        colHeader = new DataGridViewTextBoxColumn();
        colBody = new DataGridViewTextBoxColumn();
        colCreated = new DataGridViewTextBoxColumn();
        statusStrip = new StatusStrip();
        lblTotal = new ToolStripStatusLabel();
        lblDone = new ToolStripStatusLabel();
        lblLeft = new ToolStripStatusLabel();
        ((System.ComponentModel.ISupportInitialize)gridTasks).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.Location = new Point(20, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(104, 21);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Мои задачи";
        // 
        // lblUser
        // 
        lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUser.Location = new Point(540, 17);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(260, 20);
        lblUser.TabIndex = 1;
        lblUser.Text = "пользователь";
        lblUser.TextAlign = ContentAlignment.MiddleRight;
        // 
        // btnLogout
        // 
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(810, 14);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(70, 28);
        btnLogout.TabIndex = 2;
        btnLogout.Text = "Выйти";
        btnLogout.UseVisualStyleBackColor = true;
        btnLogout.Click += btnLogout_Click;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(20, 58);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(45, 15);
        lblSearch.TabIndex = 3;
        lblSearch.Text = "Поиск:";
        // 
        // txtSearch
        // 
        txtSearch.Location = new Point(76, 54);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(220, 23);
        txtSearch.TabIndex = 4;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // lblFilter
        // 
        lblFilter.AutoSize = true;
        lblFilter.Location = new Point(320, 58);
        lblFilter.Name = "lblFilter";
        lblFilter.Size = new Size(50, 15);
        lblFilter.TabIndex = 5;
        lblFilter.Text = "Фильтр:";
        // 
        // cmbFilter
        // 
        cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilter.FormattingEnabled = true;
        cmbFilter.Items.AddRange(new object[] { "Все задачи", "Активные", "Выполненные" });
        cmbFilter.Location = new Point(376, 54);
        cmbFilter.Name = "cmbFilter";
        cmbFilter.Size = new Size(170, 23);
        cmbFilter.TabIndex = 6;
        cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(20, 92);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(100, 30);
        btnAdd.TabIndex = 7;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnEdit
        // 
        btnEdit.Location = new Point(130, 92);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(100, 30);
        btnEdit.TabIndex = 8;
        btnEdit.Text = "Изменить";
        btnEdit.UseVisualStyleBackColor = true;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(240, 92);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(100, 30);
        btnDelete.TabIndex = 9;
        btnDelete.Text = "Удалить";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(350, 92);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(100, 30);
        btnRefresh.TabIndex = 10;
        btnRefresh.Text = "Обновить";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // gridTasks
        // 
        gridTasks.AllowUserToAddRows = false;
        gridTasks.AllowUserToDeleteRows = false;
        gridTasks.AllowUserToResizeRows = false;
        gridTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridTasks.AutoGenerateColumns = false;
        gridTasks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        gridTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridTasks.Columns.AddRange(new DataGridViewColumn[] { colDone, colHeader, colBody, colCreated });
        gridTasks.Location = new Point(20, 132);
        gridTasks.MultiSelect = false;
        gridTasks.Name = "gridTasks";
        gridTasks.RowHeadersVisible = false;
        gridTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridTasks.Size = new Size(860, 370);
        gridTasks.TabIndex = 11;
        gridTasks.CellClick += gridTasks_CellClick;
        gridTasks.CellDoubleClick += gridTasks_CellDoubleClick;
        gridTasks.SelectionChanged += gridTasks_SelectionChanged;
        gridTasks.KeyDown += gridTasks_KeyDown;
        // 
        // colDone
        // 
        colDone.DataPropertyName = "IsDone";
        colDone.HeaderText = "Готово";
        colDone.Name = "colDone";
        colDone.ReadOnly = true;
        colDone.Width = 70;
        // 
        // colHeader
        // 
        colHeader.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colHeader.DataPropertyName = "Header";
        colHeader.FillWeight = 40F;
        colHeader.HeaderText = "Задача";
        colHeader.Name = "colHeader";
        colHeader.ReadOnly = true;
        // 
        // colBody
        // 
        colBody.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colBody.DataPropertyName = "BodyText";
        colBody.FillWeight = 60F;
        colBody.HeaderText = "Описание";
        colBody.Name = "colBody";
        colBody.ReadOnly = true;
        // 
        // colCreated
        // 
        colCreated.DataPropertyName = "CreatedAt";
        colCreated.HeaderText = "Создана";
        colCreated.Name = "colCreated";
        colCreated.ReadOnly = true;
        colCreated.Width = 130;
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { lblTotal, lblDone, lblLeft });
        statusStrip.Location = new Point(0, 538);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(900, 22);
        statusStrip.TabIndex = 12;
        // 
        // lblTotal
        // 
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(60, 17);
        lblTotal.Text = "Всего: 0";
        // 
        // lblDone
        // 
        lblDone.Margin = new Padding(20, 3, 0, 2);
        lblDone.Name = "lblDone";
        lblDone.Size = new Size(88, 17);
        lblDone.Text = "Выполнено: 0";
        // 
        // lblLeft
        // 
        lblLeft.Margin = new Padding(20, 3, 0, 2);
        lblLeft.Name = "lblLeft";
        lblLeft.Size = new Size(76, 17);
        lblLeft.Text = "Осталось: 0";
        // 
        // TasksForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 560);
        Controls.Add(statusStrip);
        Controls.Add(gridTasks);
        Controls.Add(btnRefresh);
        Controls.Add(btnDelete);
        Controls.Add(btnEdit);
        Controls.Add(btnAdd);
        Controls.Add(cmbFilter);
        Controls.Add(lblFilter);
        Controls.Add(txtSearch);
        Controls.Add(lblSearch);
        Controls.Add(btnLogout);
        Controls.Add(lblUser);
        Controls.Add(lblTitle);
        MinimumSize = new Size(760, 480);
        Name = "TasksForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Мои задачи";
        Load += TasksForm_Load;
        ((System.ComponentModel.ISupportInitialize)gridTasks).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle = null!;
    private Label lblUser = null!;
    private Button btnLogout = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblFilter = null!;
    private ComboBox cmbFilter = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;
    private Button btnRefresh = null!;
    private DataGridView gridTasks = null!;
    private DataGridViewCheckBoxColumn colDone = null!;
    private DataGridViewTextBoxColumn colHeader = null!;
    private DataGridViewTextBoxColumn colBody = null!;
    private DataGridViewTextBoxColumn colCreated = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblTotal = null!;
    private ToolStripStatusLabel lblDone = null!;
    private ToolStripStatusLabel lblLeft = null!;
}
