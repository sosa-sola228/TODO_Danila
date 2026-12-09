using System.ComponentModel;
using TodoApp.Application.Services;
using TodoApp.Domain.Entities;

namespace TodoApp.Desktop;

public partial class TasksForm : Form
{
    private readonly TaskService? _taskService;
    private readonly User? _user;
    private BindingList<TodoTask>? _tasks;
    private List<TodoTask> _allTasks = new();
    private bool _loading;

    public TasksForm()
    {
        InitializeComponent();
    }

    public TasksForm(TaskService taskService, User user) : this()
    {
        _taskService = taskService;
        _user = user;

        lblUser.Text = user.IsAdmin ? $"{user.Login} · администратор" : user.Login;
        Text = $"Мои задачи — {user.Login}";
        cmbFilter.SelectedIndex = 0;

        KeyPreview = true;
        KeyDown += TasksForm_KeyDown;
    }

    public bool LogoutRequested { get; private set; }

    private void TasksForm_Load(object? sender, EventArgs e)
    {
        LoadTasks();
    }

    private void LoadTasks()
    {
        if (_taskService is null || _user is null)
        {
            return;
        }

        try
        {
            UseWaitCursor = true;
            _allTasks = _taskService.GetTasks(_user.Id).ToList();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            ShowError("Не удалось загрузить задачи", ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void ApplyFilter()
    {
        _loading = true;

        try
        {
            IEnumerable<TodoTask> query = _allTasks;

            string search = txtSearch.Text.Trim();

            if (search.Length > 0)
            {
                query = query.Where(task =>
                    task.Header.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    task.BodyText.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            query = cmbFilter.SelectedIndex switch
            {
                1 => query.Where(task => !task.IsDone),
                2 => query.Where(task => task.IsDone),
                _ => query
            };

            _tasks = new BindingList<TodoTask>(query.ToList());
            gridTasks.DataSource = _tasks;
        }
        finally
        {
            _loading = false;
        }

        UpdateStatus();
        UpdateButtons();
    }

    private void UpdateStatus()
    {
        int total = _allTasks.Count;
        int done = _allTasks.Count(task => task.IsDone);

        lblTotal.Text = $"Всего: {total}";
        lblDone.Text = $"Выполнено: {done}";
        lblLeft.Text = $"Осталось: {total - done}";
    }

    private void UpdateButtons()
    {
        bool hasSelection = CurrentTask() is not null;

        btnEdit.Enabled = hasSelection;
        btnDelete.Enabled = hasSelection;
    }

    private TodoTask? CurrentTask()
    {
        return gridTasks.CurrentRow?.DataBoundItem as TodoTask;
    }

    private void SelectTask(int taskId)
    {
        foreach (DataGridViewRow row in gridTasks.Rows)
        {
            if (row.DataBoundItem is TodoTask task && task.Id == taskId)
            {
                gridTasks.CurrentCell = row.Cells[colHeader.Index];
                return;
            }
        }
    }

    private void Execute(string errorMessage, Action action)
    {
        try
        {
            UseWaitCursor = true;
            action();
        }
        catch (Exception ex)
        {
            ShowError(errorMessage, ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (_taskService is null || _user is null)
        {
            return;
        }

        using var dialog = new TaskEditForm();

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        Execute("Не удалось добавить задачу", () =>
        {
            TodoTask created = _taskService.Create(_user.Id, dialog.TaskHeader, dialog.TaskBody);
            LoadTasks();
            SelectTask(created.Id);
        });
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        EditTask(CurrentTask());
    }

    private void EditTask(TodoTask? task)
    {
        if (_taskService is null || _user is null)
        {
            return;
        }

        if (task is null)
        {
            MessageBox.Show("Выберите задачу в списке.", "Изменение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new TaskEditForm(task);

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        Execute("Не удалось сохранить изменения", () =>
        {
            _taskService.Update(task.Id, _user.Id, dialog.TaskHeader, dialog.TaskBody, task.IsDone);
            LoadTasks();
            SelectTask(task.Id);
        });
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        DeleteTask(CurrentTask());
    }

    private void DeleteTask(TodoTask? task)
    {
        if (_taskService is null || _user is null)
        {
            return;
        }

        if (task is null)
        {
            MessageBox.Show("Выберите задачу в списке.", "Удаление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Удалить задачу «{task.Header}»?",
            "Удаление",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        Execute("Не удалось удалить задачу", () =>
        {
            _taskService.Delete(task.Id, _user.Id);
            LoadTasks();
        });
    }

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        LoadTasks();
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        LogoutRequested = true;
        Close();
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!_loading)
        {
            ApplyFilter();
        }
    }

    private void cmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loading)
        {
            ApplyFilter();
        }
    }

    private void gridTasks_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateButtons();
    }

    private void gridTasks_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colDone.Index)
        {
            return;
        }

        if (gridTasks.Rows[e.RowIndex].DataBoundItem is not TodoTask task)
        {
            return;
        }

        if (_taskService is null || _user is null)
        {
            return;
        }

        bool isDone = !task.IsDone;

        try
        {
            UseWaitCursor = true;
            _taskService.SetDone(task.Id, _user.Id, isDone);
            task.IsDone = isDone;
            gridTasks.InvalidateRow(e.RowIndex);
            UpdateStatus();

            if (cmbFilter.SelectedIndex != 0)
            {
                ApplyFilter();
            }
        }
        catch (Exception ex)
        {
            ShowError("Не удалось сохранить отметку", ex);
            LoadTasks();
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void gridTasks_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex != colDone.Index)
        {
            EditTask(CurrentTask());
        }
    }

    private void TasksForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.N)
        {
            e.Handled = true;
            btnAdd.PerformClick();
        }
        else if (e.Control && e.KeyCode == Keys.F)
        {
            e.Handled = true;
            txtSearch.Focus();
            txtSearch.SelectAll();
        }
        else if (e.KeyCode == Keys.F5)
        {
            e.Handled = true;
            LoadTasks();
        }
    }

    private void gridTasks_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete)
        {
            e.Handled = true;
            DeleteTask(CurrentTask());
        }
        else if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            EditTask(CurrentTask());
        }
    }

    private void ShowError(string message, Exception ex)
    {
        MessageBox.Show($"{message}: {ex.Message}", "Ошибка",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
