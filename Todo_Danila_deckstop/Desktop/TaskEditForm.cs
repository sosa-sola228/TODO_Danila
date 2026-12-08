using TodoApp.Domain.Entities;

namespace TodoApp.Desktop;

public partial class TaskEditForm : Form
{
    public TaskEditForm()
    {
        InitializeComponent();
    }

    public TaskEditForm(TodoTask? task) : this()
    {
        if (task is null)
        {
            return;
        }

        Text = "Редактирование задачи";
        txtHeader.Text = task.Header;
        txtBody.Text = task.BodyText;
    }

    public string TaskHeader => txtHeader.Text.Trim();

    public string TaskBody => txtBody.Text.Trim();

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (TaskHeader.Length == 0)
        {
            MessageBox.Show("Название задачи не может быть пустым.", "Проверка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHeader.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
