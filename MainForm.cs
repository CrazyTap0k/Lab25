using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Lab25;

public class Publication
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Type { get; set; } = "";
    public string Publisher { get; set; } = "";
}

public class Issue
{
    public int Id { get; set; }
    public int PublicationId { get; set; }
    public string Number { get; set; } = "";
    public int Month { get; set; }
    public int Year { get; set; }
}

public class Subscription
{
    public int Id { get; set; }
    public string ReaderName { get; set; } = "";
    public string Phone { get; set; } = "";
    public int PublicationId { get; set; }
}

public class LibraryDatabase
{
    public List<Publication> Publications { get; set; } = new();
    public List<Issue> Issues { get; set; } = new();
    public List<Subscription> Subscriptions { get; set; } = new();
}

public class MainForm : Form
{
    private readonly string dbFile = Path.Combine(AppContext.BaseDirectory, "periodicals_db.json");
    private LibraryDatabase db = new();

    private readonly DataGridView gridPublications = new();
    private readonly DataGridView gridIssues = new();
    private readonly DataGridView gridSubscriptions = new();

    private readonly TextBox txtTitle = new();
    private readonly TextBox txtPublisher = new();
    private readonly ComboBox cmbType = new();

    private readonly ComboBox cmbIssuePublication = new();
    private readonly TextBox txtIssueNumber = new();
    private readonly NumericUpDown numMonth = new();
    private readonly NumericUpDown numYear = new();

    private readonly TextBox txtReader = new();
    private readonly TextBox txtPhone = new();
    private readonly ComboBox cmbSubPublication = new();

    private readonly TextBox txtSearch = new();
    private readonly TextBox txtOutput = new();

    public MainForm()
    {
        Text = "Лабораторна робота 25 - Періодичні видання бібліотеки";
        Width = 1050;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;

        BuildInterface();
        LoadDatabase();
        RefreshAll();
    }

    private void BuildInterface()
    {
        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 45,
            Padding = new Padding(8),
            FlowDirection = FlowDirection.LeftToRight
        };

        var btnLoad = new Button { Text = "Підключити БД", Width = 130 };
        var btnSave = new Button { Text = "Зберегти БД", Width = 120 };
        var lblPath = new Label { Text = "Файл БД: periodicals_db.json", AutoSize = true, Padding = new Padding(10, 8, 0, 0) };
        btnLoad.Click += (_, _) => { LoadDatabase(); RefreshAll(); ShowMessage("Базу даних підключено."); };
        btnSave.Click += (_, _) => { SaveDatabase(); ShowMessage("Зміни збережено у файл БД."); };
        topPanel.Controls.Add(btnLoad);
        topPanel.Controls.Add(btnSave);
        topPanel.Controls.Add(lblPath);
        Controls.Add(topPanel);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(CreatePublicationsPage());
        tabs.TabPages.Add(CreateIssuesPage());
        tabs.TabPages.Add(CreateSubscriptionsPage());
        tabs.TabPages.Add(CreateReportsPage());
        Controls.Add(tabs);
    }

    private TabPage CreatePublicationsPage()
    {
        var page = new TabPage("Видання");
        var panel = new Panel { Dock = DockStyle.Top, Height = 105, Padding = new Padding(10) };

        var lbl1 = new Label { Text = "Назва:", Left = 10, Top = 15, Width = 80 };
        txtTitle.SetBounds(90, 12, 250, 25);
        var lbl2 = new Label { Text = "Тип:", Left = 360, Top = 15, Width = 50 };
        cmbType.SetBounds(410, 12, 160, 25);
        cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbType.Items.AddRange(new object[] { "Журнал", "Газета", "Бюлетень", "Каталог" });
        cmbType.SelectedIndex = 0;
        var lbl3 = new Label { Text = "Видавець:", Left = 10, Top = 50, Width = 80 };
        txtPublisher.SetBounds(90, 47, 250, 25);
        var btnAdd = new Button { Text = "Додати видання", Left = 360, Top = 45, Width = 150 };
        var btnDelete = new Button { Text = "Видалити обране", Left = 520, Top = 45, Width = 150 };

        btnAdd.Click += (_, _) => AddPublication();
        btnDelete.Click += (_, _) => DeleteSelectedPublication();

        panel.Controls.AddRange(new Control[] { lbl1, txtTitle, lbl2, cmbType, lbl3, txtPublisher, btnAdd, btnDelete });
        SetupGrid(gridPublications);
        page.Controls.Add(gridPublications);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage CreateIssuesPage()
    {
        var page = new TabPage("Випуски");
        var panel = new Panel { Dock = DockStyle.Top, Height = 110, Padding = new Padding(10) };

        var lbl1 = new Label { Text = "Видання:", Left = 10, Top = 15, Width = 80 };
        cmbIssuePublication.SetBounds(90, 12, 280, 25);
        cmbIssuePublication.DropDownStyle = ComboBoxStyle.DropDownList;
        var lbl2 = new Label { Text = "Номер:", Left = 390, Top = 15, Width = 60 };
        txtIssueNumber.SetBounds(450, 12, 100, 25);
        var lbl3 = new Label { Text = "Місяць:", Left = 10, Top = 50, Width = 80 };
        numMonth.SetBounds(90, 47, 80, 25);
        numMonth.Minimum = 1;
        numMonth.Maximum = 12;
        numMonth.Value = 6;
        var lbl4 = new Label { Text = "Рік:", Left = 190, Top = 50, Width = 40 };
        numYear.SetBounds(230, 47, 90, 25);
        numYear.Minimum = 2000;
        numYear.Maximum = 2100;
        numYear.Value = 2025;
        var btnAdd = new Button { Text = "Додати випуск", Left = 350, Top = 47, Width = 140 };
        var btnDelete = new Button { Text = "Видалити обране", Left = 500, Top = 47, Width = 150 };

        btnAdd.Click += (_, _) => AddIssue();
        btnDelete.Click += (_, _) => DeleteSelectedIssue();

        panel.Controls.AddRange(new Control[] { lbl1, cmbIssuePublication, lbl2, txtIssueNumber, lbl3, numMonth, lbl4, numYear, btnAdd, btnDelete });
        SetupGrid(gridIssues);
        page.Controls.Add(gridIssues);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage CreateSubscriptionsPage()
    {
        var page = new TabPage("Читачі / передплати");
        var panel = new Panel { Dock = DockStyle.Top, Height = 110, Padding = new Padding(10) };

        var lbl1 = new Label { Text = "Читач:", Left = 10, Top = 15, Width = 80 };
        txtReader.SetBounds(90, 12, 250, 25);
        var lbl2 = new Label { Text = "Телефон:", Left = 360, Top = 15, Width = 70 };
        txtPhone.SetBounds(430, 12, 140, 25);
        var lbl3 = new Label { Text = "Видання:", Left = 10, Top = 50, Width = 80 };
        cmbSubPublication.SetBounds(90, 47, 280, 25);
        cmbSubPublication.DropDownStyle = ComboBoxStyle.DropDownList;
        var btnAdd = new Button { Text = "Додати читача", Left = 390, Top = 47, Width = 140 };
        var btnDelete = new Button { Text = "Видалити обране", Left = 540, Top = 47, Width = 150 };

        btnAdd.Click += (_, _) => AddSubscription();
        btnDelete.Click += (_, _) => DeleteSelectedSubscription();

        panel.Controls.AddRange(new Control[] { lbl1, txtReader, lbl2, txtPhone, lbl3, cmbSubPublication, btnAdd, btnDelete });
        SetupGrid(gridSubscriptions);
        page.Controls.Add(gridSubscriptions);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage CreateReportsPage()
    {
        var page = new TabPage("Звіти і пошук");
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(10),
            FlowDirection = FlowDirection.LeftToRight
        };

        var btnReport1 = new Button { Text = "Звіт 1: випуски", Width = 150, Height = 30 };
        var btnReport2 = new Button { Text = "Звіт 2: передплати", Width = 170, Height = 30 };
        var lblSearch = new Label { Text = "Пошук за назвою:", AutoSize = true, Padding = new Padding(15, 7, 0, 0) };
        txtSearch.Width = 220;
        var btnSearch = new Button { Text = "Пошук", Width = 100, Height = 30 };

        btnReport1.Click += (_, _) => BuildIssuesReport();
        btnReport2.Click += (_, _) => BuildSubscriptionsReport();
        btnSearch.Click += (_, _) => SearchPublications();

        panel.Controls.Add(btnReport1);
        panel.Controls.Add(btnReport2);
        panel.Controls.Add(lblSearch);
        panel.Controls.Add(txtSearch);
        panel.Controls.Add(btnSearch);

        txtOutput.Dock = DockStyle.Fill;
        txtOutput.Multiline = true;
        txtOutput.ScrollBars = ScrollBars.Vertical;
        txtOutput.Font = new Font("Consolas", 11);

        page.Controls.Add(txtOutput);
        page.Controls.Add(panel);
        return page;
    }

    private static void SetupGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.MultiSelect = false;
    }

    private void LoadDatabase()
    {
        if (!File.Exists(dbFile))
        {
            CreateDefaultDatabase();
            SaveDatabase();
            return;
        }

        try
        {
            string json = File.ReadAllText(dbFile);
            db = JsonSerializer.Deserialize<LibraryDatabase>(json) ?? new LibraryDatabase();
        }
        catch
        {
            CreateDefaultDatabase();
        }
    }

    private void SaveDatabase()
    {
        string json = JsonSerializer.Serialize(db, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(dbFile, json);
    }

    private void CreateDefaultDatabase()
    {
        db = new LibraryDatabase();
        db.Publications.AddRange(new[]
        {
            new Publication { Id = 1, Title = "Наука і техніка", Type = "Журнал", Publisher = "Політехніка" },
            new Publication { Id = 2, Title = "Освіта України", Type = "Газета", Publisher = "Освіта" },
            new Publication { Id = 3, Title = "Комп'ютерний світ", Type = "Журнал", Publisher = "IT Press" }
        });
        db.Issues.AddRange(new[]
        {
            new Issue { Id = 1, PublicationId = 1, Number = "№1", Month = 1, Year = 2025 },
            new Issue { Id = 2, PublicationId = 1, Number = "№2", Month = 2, Year = 2025 },
            new Issue { Id = 3, PublicationId = 3, Number = "№5", Month = 5, Year = 2025 }
        });
        db.Subscriptions.AddRange(new[]
        {
            new Subscription { Id = 1, ReaderName = "Іван Гребенюк", Phone = "+380000000001", PublicationId = 1 },
            new Subscription { Id = 2, ReaderName = "Олег Петренко", Phone = "+380000000002", PublicationId = 3 }
        });
    }

    private void RefreshAll()
    {
        RefreshPublicationGrid();
        RefreshIssueGrid();
        RefreshSubscriptionGrid();
        RefreshCombos();
    }

    private void RefreshPublicationGrid()
    {
        gridPublications.DataSource = null;
        gridPublications.DataSource = db.Publications
            .Select(p => new { p.Id, Назва = p.Title, Тип = p.Type, Видавець = p.Publisher })
            .ToList();
    }

    private void RefreshIssueGrid()
    {
        gridIssues.DataSource = null;
        gridIssues.DataSource = db.Issues
            .Select(i => new
            {
                i.Id,
                Видання = GetPublicationTitle(i.PublicationId),
                Номер = i.Number,
                Місяць = i.Month,
                Рік = i.Year
            })
            .ToList();
    }

    private void RefreshSubscriptionGrid()
    {
        gridSubscriptions.DataSource = null;
        gridSubscriptions.DataSource = db.Subscriptions
            .Select(s => new
            {
                s.Id,
                Читач = s.ReaderName,
                Телефон = s.Phone,
                Видання = GetPublicationTitle(s.PublicationId)
            })
            .ToList();
    }

    private void RefreshCombos()
    {
        var items = db.Publications.Select(p => new ComboItem(p.Id, p.Title)).ToList();
        cmbIssuePublication.DataSource = null;
        cmbIssuePublication.DataSource = items.ToList();
        cmbIssuePublication.DisplayMember = "Text";
        cmbIssuePublication.ValueMember = "Id";

        cmbSubPublication.DataSource = null;
        cmbSubPublication.DataSource = items.ToList();
        cmbSubPublication.DisplayMember = "Text";
        cmbSubPublication.ValueMember = "Id";
    }

    private void AddPublication()
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            ShowMessage("Введіть назву видання.");
            return;
        }

        db.Publications.Add(new Publication
        {
            Id = NextId(db.Publications.Select(p => p.Id)),
            Title = txtTitle.Text.Trim(),
            Type = cmbType.Text,
            Publisher = txtPublisher.Text.Trim()
        });
        txtTitle.Clear();
        txtPublisher.Clear();
        SaveDatabase();
        RefreshAll();
    }

    private void AddIssue()
    {
        if (cmbIssuePublication.SelectedItem is not ComboItem publication || string.IsNullOrWhiteSpace(txtIssueNumber.Text))
        {
            ShowMessage("Виберіть видання і введіть номер випуску.");
            return;
        }

        db.Issues.Add(new Issue
        {
            Id = NextId(db.Issues.Select(i => i.Id)),
            PublicationId = publication.Id,
            Number = txtIssueNumber.Text.Trim(),
            Month = (int)numMonth.Value,
            Year = (int)numYear.Value
        });
        txtIssueNumber.Clear();
        SaveDatabase();
        RefreshAll();
    }

    private void AddSubscription()
    {
        if (cmbSubPublication.SelectedItem is not ComboItem publication || string.IsNullOrWhiteSpace(txtReader.Text))
        {
            ShowMessage("Введіть ПІБ читача і виберіть видання.");
            return;
        }

        db.Subscriptions.Add(new Subscription
        {
            Id = NextId(db.Subscriptions.Select(s => s.Id)),
            ReaderName = txtReader.Text.Trim(),
            Phone = txtPhone.Text.Trim(),
            PublicationId = publication.Id
        });
        txtReader.Clear();
        txtPhone.Clear();
        SaveDatabase();
        RefreshAll();
    }

    private void DeleteSelectedPublication()
    {
        int? id = GetSelectedId(gridPublications);
        if (id == null) return;
        db.Publications.RemoveAll(p => p.Id == id.Value);
        db.Issues.RemoveAll(i => i.PublicationId == id.Value);
        db.Subscriptions.RemoveAll(s => s.PublicationId == id.Value);
        SaveDatabase();
        RefreshAll();
    }

    private void DeleteSelectedIssue()
    {
        int? id = GetSelectedId(gridIssues);
        if (id == null) return;
        db.Issues.RemoveAll(i => i.Id == id.Value);
        SaveDatabase();
        RefreshAll();
    }

    private void DeleteSelectedSubscription()
    {
        int? id = GetSelectedId(gridSubscriptions);
        if (id == null) return;
        db.Subscriptions.RemoveAll(s => s.Id == id.Value);
        SaveDatabase();
        RefreshAll();
    }

    private void BuildIssuesReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("ЗВІТ 1. Кількість випусків по кожному періодичному виданню");
        sb.AppendLine(new string('-', 70));
        foreach (var p in db.Publications)
        {
            int count = db.Issues.Count(i => i.PublicationId == p.Id);
            sb.AppendLine($"{p.Title,-30} | {p.Type,-10} | випусків: {count}");
        }
        txtOutput.Text = sb.ToString();
    }

    private void BuildSubscriptionsReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("ЗВІТ 2. Передплати читачів по виданнях");
        sb.AppendLine(new string('-', 70));
        foreach (var p in db.Publications)
        {
            var readers = db.Subscriptions.Where(s => s.PublicationId == p.Id).ToList();
            sb.AppendLine($"{p.Title} — читачів: {readers.Count}");
            foreach (var reader in readers)
                sb.AppendLine($"   {reader.ReaderName}, телефон: {reader.Phone}");
        }
        txtOutput.Text = sb.ToString();
    }

    private void SearchPublications()
    {
        string query = txtSearch.Text.Trim().ToLower();
        var found = db.Publications.Where(p => p.Title.ToLower().Contains(query)).ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"Пошук за назвою: {txtSearch.Text}");
        sb.AppendLine(new string('-', 70));
        if (found.Count == 0)
        {
            sb.AppendLine("Нічого не знайдено.");
        }
        else
        {
            foreach (var p in found)
            {
                sb.AppendLine($"ID: {p.Id}; Назва: {p.Title}; Тип: {p.Type}; Видавець: {p.Publisher}");
                sb.AppendLine($"Випусків: {db.Issues.Count(i => i.PublicationId == p.Id)}");
                sb.AppendLine($"Передплат: {db.Subscriptions.Count(s => s.PublicationId == p.Id)}");
                sb.AppendLine();
            }
        }
        txtOutput.Text = sb.ToString();
    }

    private string GetPublicationTitle(int id)
    {
        return db.Publications.FirstOrDefault(p => p.Id == id)?.Title ?? "Невідомо";
    }

    private static int NextId(IEnumerable<int> ids)
    {
        return ids.Any() ? ids.Max() + 1 : 1;
    }

    private static int? GetSelectedId(DataGridView grid)
    {
        if (grid.CurrentRow == null) return null;
        object? value = grid.CurrentRow.Cells["Id"].Value;
        return value is int id ? id : null;
    }

    private static void ShowMessage(string text)
    {
        MessageBox.Show(text, "ЛР25", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private record ComboItem(int Id, string Text);
}
