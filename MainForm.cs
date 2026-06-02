using Microsoft.Data.Sqlite;
using System.Data;
using System.Globalization;
using System.Text;

namespace Lab25;

public sealed class MainForm : Form
{
    private readonly string _dbPath;
    private readonly string _connectionString;

    private TabControl tabs = null!;

    private DataGridView gridDepartments = null!;
    private DataGridView gridTeachers = null!;
    private DataGridView gridDisciplines = null!;
    private DataGridView gridReport = null!;

    private TextBox txtSearchDepartment = null!;

    private TextBox txtDeptName = null!;
    private TextBox txtDeptFaculty = null!;
    private TextBox txtDeptHead = null!;
    private TextBox txtDeptBuilding = null!;
    private TextBox txtDeptRoom = null!;
    private TextBox txtDeptPhone = null!;
    private TextBox txtDeptEmail = null!;

    private ComboBox comboDeptForTeacher = null!;
    private TextBox txtTeacherFullName = null!;
    private TextBox txtTeacherPosition = null!;
    private TextBox txtTeacherDegree = null!;
    private TextBox txtTeacherEmail = null!;
    private TextBox txtTeacherPhone = null!;

    private ComboBox comboDeptForDiscipline = null!;
    private TextBox txtDisciplineName = null!;
    private NumericUpDown numDisciplineHours = null!;
    private NumericUpDown numDisciplineSemester = null!;
    private ComboBox comboControlType = null!;

    private ComboBox comboReport = null!;

    public MainForm()
    {
        string dataFolder = Path.Combine(Application.StartupPath, "Data");
        Directory.CreateDirectory(dataFolder);

        _dbPath = Path.Combine(dataFolder, "departments.db");
        _connectionString = $"Data Source={_dbPath}";

        InitializeComponent();
        CreateDatabaseIfNeeded();
        LoadAllData();
    }

    private void InitializeComponent()
    {
        Text = "ЛР25 — Кафедри ЗВО";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1150, 720);
        Size = new Size(1250, 780);

        var mainPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };

        mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var dbLabel = new Label
        {
            Text = $"База даних SQLite: {_dbPath}",
            AutoSize = true,
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        tabs = new TabControl
        {
            Dock = DockStyle.Fill
        };

        tabs.TabPages.Add(CreateDepartmentsTab());
        tabs.TabPages.Add(CreateTeachersTab());
        tabs.TabPages.Add(CreateDisciplinesTab());
        tabs.TabPages.Add(CreateReportsTab());

        mainPanel.Controls.Add(dbLabel, 0, 0);
        mainPanel.Controls.Add(tabs, 0, 1);

        Controls.Add(mainPanel);
    }

    private TabPage CreateDepartmentsTab()
    {
        var page = new TabPage("Кафедри");

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 4,
            ColumnCount = 1
        };

        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(10)
        };

        txtSearchDepartment = new TextBox
        {
            Width = 300
        };

        var btnSearch = CreateButton("Пошук за назвою");
        btnSearch.Click += (_, _) => LoadDepartments(txtSearchDepartment.Text.Trim());

        var btnResetSearch = CreateButton("Показати всі");
        btnResetSearch.Click += (_, _) =>
        {
            txtSearchDepartment.Clear();
            LoadDepartments();
        };

        searchPanel.Controls.Add(new Label
        {
            Text = "Назва кафедри:",
            AutoSize = true,
            Padding = new Padding(0, 6, 0, 0)
        });
        searchPanel.Controls.Add(txtSearchDepartment);
        searchPanel.Controls.Add(btnSearch);
        searchPanel.Controls.Add(btnResetSearch);

        var inputPanel = CreateInputPanel(4);

        txtDeptName = CreateTextBox();
        txtDeptFaculty = CreateTextBox();
        txtDeptHead = CreateTextBox();
        txtDeptBuilding = CreateTextBox();
        txtDeptRoom = CreateTextBox();
        txtDeptPhone = CreateTextBox();
        txtDeptEmail = CreateTextBox();

        AddField(inputPanel, "Назва кафедри*", txtDeptName, 0, 0);
        AddField(inputPanel, "Факультет*", txtDeptFaculty, 0, 1);
        AddField(inputPanel, "Завідувач", txtDeptHead, 1, 0);
        AddField(inputPanel, "Корпус", txtDeptBuilding, 1, 1);
        AddField(inputPanel, "Аудиторія", txtDeptRoom, 2, 0);
        AddField(inputPanel, "Телефон", txtDeptPhone, 2, 1);
        AddField(inputPanel, "Email", txtDeptEmail, 3, 0);

        gridDepartments = CreateGrid();
        gridDepartments.SelectionChanged += (_, _) => FillDepartmentInputsFromGrid();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(10)
        };

        var btnAdd = CreateButton("Додати");
        btnAdd.Click += AddDepartment_Click;

        var btnUpdate = CreateButton("Змінити");
        btnUpdate.Click += UpdateDepartment_Click;

        var btnDelete = CreateButton("Видалити");
        btnDelete.Click += DeleteDepartment_Click;

        var btnClear = CreateButton("Очистити поля");
        btnClear.Click += (_, _) => ClearDepartmentInputs();

        buttons.Controls.AddRange([btnAdd, btnUpdate, btnDelete, btnClear]);

        root.Controls.Add(searchPanel, 0, 0);
        root.Controls.Add(inputPanel, 0, 1);
        root.Controls.Add(gridDepartments, 0, 2);
        root.Controls.Add(buttons, 0, 3);

        page.Controls.Add(root);
        return page;
    }

    private TabPage CreateTeachersTab()
    {
        var page = new TabPage("Викладачі");

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };

        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var inputPanel = CreateInputPanel(3);

        comboDeptForTeacher = CreateComboBox();
        txtTeacherFullName = CreateTextBox();
        txtTeacherPosition = CreateTextBox();
        txtTeacherDegree = CreateTextBox();
        txtTeacherEmail = CreateTextBox();
        txtTeacherPhone = CreateTextBox();

        AddField(inputPanel, "ПІБ викладача*", txtTeacherFullName, 0, 0);
        AddField(inputPanel, "Кафедра*", comboDeptForTeacher, 0, 1);
        AddField(inputPanel, "Посада", txtTeacherPosition, 1, 0);
        AddField(inputPanel, "Науковий ступінь", txtTeacherDegree, 1, 1);
        AddField(inputPanel, "Email", txtTeacherEmail, 2, 0);
        AddField(inputPanel, "Телефон", txtTeacherPhone, 2, 1);

        gridTeachers = CreateGrid();
        gridTeachers.SelectionChanged += (_, _) => FillTeacherInputsFromGrid();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(10)
        };

        var btnAdd = CreateButton("Додати");
        btnAdd.Click += AddTeacher_Click;

        var btnUpdate = CreateButton("Змінити");
        btnUpdate.Click += UpdateTeacher_Click;

        var btnDelete = CreateButton("Видалити");
        btnDelete.Click += DeleteTeacher_Click;

        var btnClear = CreateButton("Очистити поля");
        btnClear.Click += (_, _) => ClearTeacherInputs();

        buttons.Controls.AddRange([btnAdd, btnUpdate, btnDelete, btnClear]);

        root.Controls.Add(inputPanel, 0, 0);
        root.Controls.Add(gridTeachers, 0, 1);
        root.Controls.Add(buttons, 0, 2);

        page.Controls.Add(root);
        return page;
    }

    private TabPage CreateDisciplinesTab()
    {
        var page = new TabPage("Дисципліни");

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };

        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var inputPanel = CreateInputPanel(3);

        comboDeptForDiscipline = CreateComboBox();
        txtDisciplineName = CreateTextBox();

        numDisciplineHours = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 1000,
            Value = 90,
            Dock = DockStyle.Fill
        };

        numDisciplineSemester = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 12,
            Value = 1,
            Dock = DockStyle.Fill
        };

        comboControlType = CreateComboBox();
        comboControlType.Items.AddRange(["іспит", "залік", "диференційований залік", "курсова робота"]);
        comboControlType.SelectedIndex = 0;

        AddField(inputPanel, "Назва дисципліни*", txtDisciplineName, 0, 0);
        AddField(inputPanel, "Кафедра*", comboDeptForDiscipline, 0, 1);
        AddField(inputPanel, "Кількість годин*", numDisciplineHours, 1, 0);
        AddField(inputPanel, "Семестр*", numDisciplineSemester, 1, 1);
        AddField(inputPanel, "Форма контролю*", comboControlType, 2, 0);

        gridDisciplines = CreateGrid();
        gridDisciplines.SelectionChanged += (_, _) => FillDisciplineInputsFromGrid();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(10)
        };

        var btnAdd = CreateButton("Додати");
        btnAdd.Click += AddDiscipline_Click;

        var btnUpdate = CreateButton("Змінити");
        btnUpdate.Click += UpdateDiscipline_Click;

        var btnDelete = CreateButton("Видалити");
        btnDelete.Click += DeleteDiscipline_Click;

        var btnClear = CreateButton("Очистити поля");
        btnClear.Click += (_, _) => ClearDisciplineInputs();

        buttons.Controls.AddRange([btnAdd, btnUpdate, btnDelete, btnClear]);

        root.Controls.Add(inputPanel, 0, 0);
        root.Controls.Add(gridDisciplines, 0, 1);
        root.Controls.Add(buttons, 0, 2);

        page.Controls.Add(root);
        return page;
    }

    private TabPage CreateReportsTab()
    {
        var page = new TabPage("Звіти");

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };

        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(10)
        };

        comboReport = CreateComboBox();
        comboReport.Width = 420;
        comboReport.Items.AddRange(
        [
            "Звіт 1. Кількість викладачів і дисциплін по кафедрах",
            "Звіт 2. Дисципліни з обсягом понад 60 годин"
        ]);
        comboReport.SelectedIndex = 0;

        var btnBuild = CreateButton("Побудувати звіт");
        btnBuild.Click += BuildReport_Click;

        var btnExport = CreateButton("Експорт CSV");
        btnExport.Click += ExportReport_Click;

        topPanel.Controls.Add(new Label
        {
            Text = "Оберіть звіт:",
            AutoSize = true,
            Padding = new Padding(0, 6, 0, 0)
        });
        topPanel.Controls.Add(comboReport);
        topPanel.Controls.Add(btnBuild);
        topPanel.Controls.Add(btnExport);

        gridReport = CreateGrid();

        root.Controls.Add(topPanel, 0, 0);
        root.Controls.Add(gridReport, 0, 1);

        page.Controls.Add(root);
        return page;
    }

    private void CreateDatabaseIfNeeded()
    {
        using var connection = OpenConnection();

        ExecuteCommand(connection, """
            CREATE TABLE IF NOT EXISTS Departments (
                DepartmentId INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE,
                Faculty TEXT NOT NULL,
                Head TEXT,
                Building TEXT,
                Room TEXT,
                Phone TEXT,
                Email TEXT
            );
            """);

        ExecuteCommand(connection, """
            CREATE TABLE IF NOT EXISTS Teachers (
                TeacherId INTEGER PRIMARY KEY AUTOINCREMENT,
                DepartmentId INTEGER NOT NULL,
                FullName TEXT NOT NULL,
                Position TEXT,
                Degree TEXT,
                Email TEXT,
                Phone TEXT,
                FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId) ON DELETE CASCADE
            );
            """);

        ExecuteCommand(connection, """
            CREATE TABLE IF NOT EXISTS Disciplines (
                DisciplineId INTEGER PRIMARY KEY AUTOINCREMENT,
                DepartmentId INTEGER NOT NULL,
                Name TEXT NOT NULL,
                Hours INTEGER NOT NULL CHECK (Hours > 0),
                Semester INTEGER NOT NULL CHECK (Semester BETWEEN 1 AND 12),
                ControlType TEXT NOT NULL,
                FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId) ON DELETE CASCADE
            );
            """);

        long count = Convert.ToInt64(ExecuteScalar("SELECT COUNT(*) FROM Departments;"), CultureInfo.InvariantCulture);
        if (count == 0)
        {
            SeedDatabase();
        }
    }

    private void SeedDatabase()
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        long cs = InsertDepartment(
            connection,
            transaction,
            "Кафедра комп'ютерних наук",
            "Факультет інформаційних технологій",
            "д.т.н. Петренко О. М.",
            "А",
            "301",
            "+380501112233",
            "cs@university.edu.ua");

        long se = InsertDepartment(
            connection,
            transaction,
            "Кафедра програмної інженерії",
            "Факультет інформаційних технологій",
            "к.т.н. Іваненко І. В.",
            "Б",
            "214",
            "+380672223344",
            "se@university.edu.ua");

        long cyber = InsertDepartment(
            connection,
            transaction,
            "Кафедра кібербезпеки та телекомунікацій",
            "Факультет інформаційних технологій",
            "д.т.н. Шевченко Н. П.",
            "В",
            "105",
            "+380633334455",
            "cyber@university.edu.ua");

        ExecuteCommand(connection, transaction, """
            INSERT INTO Teachers (DepartmentId, FullName, Position, Degree, Email, Phone)
            VALUES
            (@d1, 'Сидоренко Марина Ігорівна', 'доцент', 'кандидат технічних наук', 'sydorenko@university.edu.ua', '+380501010101'),
            (@d1, 'Кравець Андрій Сергійович', 'старший викладач', 'магістр', 'kravets@university.edu.ua', '+380502020202'),
            (@d2, 'Мельник Олена Петрівна', 'професор', 'доктор технічних наук', 'melnyk@university.edu.ua', '+380503030303'),
            (@d2, 'Бондар Роман Васильович', 'асистент', 'магістр', 'bondar@university.edu.ua', '+380504040404'),
            (@d3, 'Гончарук Тарас Олегович', 'доцент', 'кандидат технічних наук', 'honcharuk@university.edu.ua', '+380505050505'),
            (@d3, 'Литвин Наталія Вікторівна', 'старший викладач', 'магістр', 'lytvyn@university.edu.ua', '+380506060606');
            """,
            P("@d1", cs),
            P("@d2", se),
            P("@d3", cyber));

        ExecuteCommand(connection, transaction, """
            INSERT INTO Disciplines (DepartmentId, Name, Hours, Semester, ControlType)
            VALUES
            (@d1, 'Алгоритми та структури даних', 120, 2, 'іспит'),
            (@d1, 'Бази даних', 90, 4, 'іспит'),
            (@d2, 'Об’єктно-орієнтоване програмування', 120, 3, 'іспит'),
            (@d2, 'Проєктування програмного забезпечення', 75, 5, 'диференційований залік'),
            (@d3, 'Основи кібербезпеки', 90, 4, 'іспит'),
            (@d3, 'Комп’ютерні мережі', 60, 3, 'залік');
            """,
            P("@d1", cs),
            P("@d2", se),
            P("@d3", cyber));

        transaction.Commit();
    }

    private static long InsertDepartment(
        SqliteConnection connection,
        SqliteTransaction transaction,
        string name,
        string faculty,
        string head,
        string building,
        string room,
        string phone,
        string email)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Departments (Name, Faculty, Head, Building, Room, Phone, Email)
            VALUES (@name, @faculty, @head, @building, @room, @phone, @email);
            """;

        command.Parameters.Add(P("@name", name));
        command.Parameters.Add(P("@faculty", faculty));
        command.Parameters.Add(P("@head", head));
        command.Parameters.Add(P("@building", building));
        command.Parameters.Add(P("@room", room));
        command.Parameters.Add(P("@phone", phone));
        command.Parameters.Add(P("@email", email));
        command.ExecuteNonQuery();

        command.Parameters.Clear();
        command.CommandText = "SELECT last_insert_rowid();";
        return Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    private void LoadAllData()
    {
        LoadDepartments();
        LoadDepartmentCombos();
        LoadTeachers();
        LoadDisciplines();
        BuildReport_Click(this, EventArgs.Empty);
    }

    private void LoadDepartments(string filter = "")
    {
        DataTable table;

        if (string.IsNullOrWhiteSpace(filter))
        {
            table = GetDataTable("""
                SELECT
                    DepartmentId,
                    Name AS 'Назва кафедри',
                    Faculty AS 'Факультет',
                    Head AS 'Завідувач',
                    Building AS 'Корпус',
                    Room AS 'Аудиторія',
                    Phone AS 'Телефон',
                    Email AS 'Email'
                FROM Departments
                ORDER BY Name;
                """);
        }
        else
        {
            table = GetDataTable("""
                SELECT
                    DepartmentId,
                    Name AS 'Назва кафедри',
                    Faculty AS 'Факультет',
                    Head AS 'Завідувач',
                    Building AS 'Корпус',
                    Room AS 'Аудиторія',
                    Phone AS 'Телефон',
                    Email AS 'Email'
                FROM Departments
                WHERE Name LIKE @filter
                ORDER BY Name;
                """,
                P("@filter", $"%{filter}%"));
        }

        gridDepartments.DataSource = table;
        HideColumn(gridDepartments, "DepartmentId");
    }

    private void LoadTeachers()
    {
        var table = GetDataTable("""
            SELECT
                t.TeacherId,
                t.DepartmentId,
                d.Name AS 'Кафедра',
                t.FullName AS 'ПІБ викладача',
                t.Position AS 'Посада',
                t.Degree AS 'Науковий ступінь',
                t.Email AS 'Email',
                t.Phone AS 'Телефон'
            FROM Teachers t
            INNER JOIN Departments d ON d.DepartmentId = t.DepartmentId
            ORDER BY d.Name, t.FullName;
            """);

        gridTeachers.DataSource = table;
        HideColumn(gridTeachers, "TeacherId");
        HideColumn(gridTeachers, "DepartmentId");
    }

    private void LoadDisciplines()
    {
        var table = GetDataTable("""
            SELECT
                s.DisciplineId,
                s.DepartmentId,
                d.Name AS 'Кафедра',
                s.Name AS 'Дисципліна',
                s.Hours AS 'Години',
                s.Semester AS 'Семестр',
                s.ControlType AS 'Форма контролю'
            FROM Disciplines s
            INNER JOIN Departments d ON d.DepartmentId = s.DepartmentId
            ORDER BY d.Name, s.Semester, s.Name;
            """);

        gridDisciplines.DataSource = table;
        HideColumn(gridDisciplines, "DisciplineId");
        HideColumn(gridDisciplines, "DepartmentId");
    }

    private void LoadDepartmentCombos()
    {
        var departments = GetDataTable("""
            SELECT DepartmentId, Name
            FROM Departments
            ORDER BY Name;
            """);

        comboDeptForTeacher.DataSource = departments.Copy();
        comboDeptForTeacher.DisplayMember = "Name";
        comboDeptForTeacher.ValueMember = "DepartmentId";

        comboDeptForDiscipline.DataSource = departments.Copy();
        comboDeptForDiscipline.DisplayMember = "Name";
        comboDeptForDiscipline.ValueMember = "DepartmentId";
    }

    private void AddDepartment_Click(object? sender, EventArgs e)
    {
        if (!RequireText(txtDeptName, "Назва кафедри")) return;
        if (!RequireText(txtDeptFaculty, "Факультет")) return;

        try
        {
            ExecuteNonQuery("""
                INSERT INTO Departments (Name, Faculty, Head, Building, Room, Phone, Email)
                VALUES (@name, @faculty, @head, @building, @room, @phone, @email);
                """,
                P("@name", txtDeptName.Text.Trim()),
                P("@faculty", txtDeptFaculty.Text.Trim()),
                P("@head", DbText(txtDeptHead)),
                P("@building", DbText(txtDeptBuilding)),
                P("@room", DbText(txtDeptRoom)),
                P("@phone", DbText(txtDeptPhone)),
                P("@email", DbText(txtDeptEmail)));

            ClearDepartmentInputs();
            LoadAllData();
            MessageBox.Show("Кафедру додано.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("Кафедра з такою назвою вже існує.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateDepartment_Click(object? sender, EventArgs e)
    {
        int? id = GetSelectedId(gridDepartments, "DepartmentId");
        if (id is null)
        {
            MessageBox.Show("Оберіть кафедру в таблиці.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!RequireText(txtDeptName, "Назва кафедри")) return;
        if (!RequireText(txtDeptFaculty, "Факультет")) return;

        try
        {
            ExecuteNonQuery("""
                UPDATE Departments
                SET
                    Name = @name,
                    Faculty = @faculty,
                    Head = @head,
                    Building = @building,
                    Room = @room,
                    Phone = @phone,
                    Email = @email
                WHERE DepartmentId = @id;
                """,
                P("@name", txtDeptName.Text.Trim()),
                P("@faculty", txtDeptFaculty.Text.Trim()),
                P("@head", DbText(txtDeptHead)),
                P("@building", DbText(txtDeptBuilding)),
                P("@room", DbText(txtDeptRoom)),
                P("@phone", DbText(txtDeptPhone)),
                P("@email", DbText(txtDeptEmail)),
                P("@id", id.Value));

            LoadAllData();
            MessageBox.Show("Кафедру змінено.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("Кафедра з такою назвою вже існує.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void DeleteDepartment_Click(object? sender, EventArgs e)
    {
        int? id = GetSelectedId(gridDepartments, "DepartmentId");
        if (id is null)
        {
            MessageBox.Show("Оберіть кафедру в таблиці.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show(
            "Видалити кафедру? Разом із нею будуть видалені її викладачі та дисципліни.",
            "Підтвердження",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.OK) return;

        ExecuteNonQuery("DELETE FROM Departments WHERE DepartmentId = @id;", P("@id", id.Value));

        ClearDepartmentInputs();
        LoadAllData();
    }

    private void AddTeacher_Click(object? sender, EventArgs e)
    {
        if (!RequireText(txtTeacherFullName, "ПІБ викладача")) return;

        int? departmentId = GetComboId(comboDeptForTeacher);
        if (departmentId is null)
        {
            MessageBox.Show("Спочатку додайте кафедру.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ExecuteNonQuery("""
            INSERT INTO Teachers (DepartmentId, FullName, Position, Degree, Email, Phone)
            VALUES (@departmentId, @fullName, @position, @degree, @email, @phone);
            """,
            P("@departmentId", departmentId.Value),
            P("@fullName", txtTeacherFullName.Text.Trim()),
            P("@position", DbText(txtTeacherPosition)),
            P("@degree", DbText(txtTeacherDegree)),
            P("@email", DbText(txtTeacherEmail)),
            P("@phone", DbText(txtTeacherPhone)));

        ClearTeacherInputs();
        LoadTeachers();
        BuildReport_Click(this, EventArgs.Empty);
    }

    private void UpdateTeacher_Click(object? sender, EventArgs e)
    {
        int? id = GetSelectedId(gridTeachers, "TeacherId");
        if (id is null)
        {
            MessageBox.Show("Оберіть викладача в таблиці.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!RequireText(txtTeacherFullName, "ПІБ викладача")) return;

        int? departmentId = GetComboId(comboDeptForTeacher);
        if (departmentId is null) return;

        ExecuteNonQuery("""
            UPDATE Teachers
            SET
                DepartmentId = @departmentId,
                FullName = @fullName,
                Position = @position,
                Degree = @degree,
                Email = @email,
                Phone = @phone
            WHERE TeacherId = @id;
            """,
            P("@departmentId", departmentId.Value),
            P("@fullName", txtTeacherFullName.Text.Trim()),
            P("@position", DbText(txtTeacherPosition)),
            P("@degree", DbText(txtTeacherDegree)),
            P("@email", DbText(txtTeacherEmail)),
            P("@phone", DbText(txtTeacherPhone)),
            P("@id", id.Value));

        LoadTeachers();
        BuildReport_Click(this, EventArgs.Empty);
    }

    private void DeleteTeacher_Click(object? sender, EventArgs e)
    {
        int? id = GetSelectedId(gridTeachers, "TeacherId");
        if (id is null)
        {
            MessageBox.Show("Оберіть викладача в таблиці.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show(
            "Видалити викладача?",
            "Підтвердження",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.OK) return;

        ExecuteNonQuery("DELETE FROM Teachers WHERE TeacherId = @id;", P("@id", id.Value));

        ClearTeacherInputs();
        LoadTeachers();
        BuildReport_Click(this, EventArgs.Empty);
    }

    private void AddDiscipline_Click(object? sender, EventArgs e)
    {
        if (!RequireText(txtDisciplineName, "Назва дисципліни")) return;

        int? departmentId = GetComboId(comboDeptForDiscipline);
        if (departmentId is null)
        {
            MessageBox.Show("Спочатку додайте кафедру.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ExecuteNonQuery("""
            INSERT INTO Disciplines (DepartmentId, Name, Hours, Semester, ControlType)
            VALUES (@departmentId, @name, @hours, @semester, @controlType);
            """,
            P("@departmentId", departmentId.Value),
            P("@name", txtDisciplineName.Text.Trim()),
            P("@hours", (int)numDisciplineHours.Value),
            P("@semester", (int)numDisciplineSemester.Value),
            P("@controlType", comboControlType.Text));

        ClearDisciplineInputs();
        LoadDisciplines();
        BuildReport_Click(this, EventArgs.Empty);
    }

    private void UpdateDiscipline_Click(object? sender, EventArgs e)
    {
        int? id = GetSelectedId(gridDisciplines, "DisciplineId");
        if (id is null)
        {
            MessageBox.Show("Оберіть дисципліну в таблиці.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!RequireText(txtDisciplineName, "Назва дисципліни")) return;

        int? departmentId = GetComboId(comboDeptForDiscipline);
        if (departmentId is null) return;

        ExecuteNonQuery("""
            UPDATE Disciplines
            SET
                DepartmentId = @departmentId,
                Name = @name,
                Hours = @hours,
                Semester = @semester,
                ControlType = @controlType
            WHERE DisciplineId = @id;
            """,
            P("@departmentId", departmentId.Value),
            P("@name", txtDisciplineName.Text.Trim()),
            P("@hours", (int)numDisciplineHours.Value),
            P("@semester", (int)numDisciplineSemester.Value),
            P("@controlType", comboControlType.Text),
            P("@id", id.Value));

        LoadDisciplines();
        BuildReport_Click(this, EventArgs.Empty);
    }

    private void DeleteDiscipline_Click(object? sender, EventArgs e)
    {
        int? id = GetSelectedId(gridDisciplines, "DisciplineId");
        if (id is null)
        {
            MessageBox.Show("Оберіть дисципліну в таблиці.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show(
            "Видалити дисципліну?",
            "Підтвердження",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.OK) return;

        ExecuteNonQuery("DELETE FROM Disciplines WHERE DisciplineId = @id;", P("@id", id.Value));

        ClearDisciplineInputs();
        LoadDisciplines();
        BuildReport_Click(this, EventArgs.Empty);
    }

    private void BuildReport_Click(object? sender, EventArgs e)
    {
        if (comboReport.SelectedIndex == 0)
        {
            gridReport.DataSource = GetDataTable("""
                SELECT
                    d.Name AS 'Кафедра',
                    d.Faculty AS 'Факультет',
                    COALESCE(t.TeachersCount, 0) AS 'Кількість викладачів',
                    COALESCE(s.DisciplinesCount, 0) AS 'Кількість дисциплін',
                    COALESCE(s.TotalHours, 0) AS 'Усього годин'
                FROM Departments d
                LEFT JOIN (
                    SELECT DepartmentId, COUNT(*) AS TeachersCount
                    FROM Teachers
                    GROUP BY DepartmentId
                ) t ON t.DepartmentId = d.DepartmentId
                LEFT JOIN (
                    SELECT DepartmentId, COUNT(*) AS DisciplinesCount, SUM(Hours) AS TotalHours
                    FROM Disciplines
                    GROUP BY DepartmentId
                ) s ON s.DepartmentId = d.DepartmentId
                ORDER BY d.Name;
                """);
        }
        else
        {
            gridReport.DataSource = GetDataTable("""
                SELECT
                    d.Name AS 'Кафедра',
                    s.Name AS 'Дисципліна',
                    s.Hours AS 'Години',
                    s.Semester AS 'Семестр',
                    s.ControlType AS 'Форма контролю'
                FROM Disciplines s
                INNER JOIN Departments d ON d.DepartmentId = s.DepartmentId
                WHERE s.Hours > 60
                ORDER BY s.Hours DESC, s.Name;
                """);
        }
    }

    private void ExportReport_Click(object? sender, EventArgs e)
    {
        if (gridReport.DataSource is not DataTable table || table.Rows.Count == 0)
        {
            MessageBox.Show("Спочатку побудуйте звіт.", "Експорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Зберегти звіт",
            Filter = "CSV файл (*.csv)|*.csv",
            FileName = "report.csv"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        using var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        writer.WriteLine(string.Join(";", table.Columns.Cast<DataColumn>().Select(c => CsvEscape(c.ColumnName))));

        foreach (DataRow row in table.Rows)
        {
            writer.WriteLine(string.Join(";", table.Columns.Cast<DataColumn>().Select(c => CsvEscape(row[c]))));
        }

        MessageBox.Show("Звіт експортовано.", "Експорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }

    private DataTable GetDataTable(string sql, params SqliteParameter[] parameters)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText = sql;

        foreach (var parameter in parameters)
        {
            command.Parameters.Add(parameter);
        }

        using var reader = command.ExecuteReader();

        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    private void ExecuteNonQuery(string sql, params SqliteParameter[] parameters)
    {
        using var connection = OpenConnection();
        ExecuteCommand(connection, sql, parameters);
    }

    private static void ExecuteCommand(SqliteConnection connection, string sql, params SqliteParameter[] parameters)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;

        foreach (var parameter in parameters)
        {
            command.Parameters.Add(parameter);
        }

        command.ExecuteNonQuery();
    }

    private static void ExecuteCommand(SqliteConnection connection, SqliteTransaction transaction, string sql, params SqliteParameter[] parameters)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;

        foreach (var parameter in parameters)
        {
            command.Parameters.Add(parameter);
        }

        command.ExecuteNonQuery();
    }

    private object? ExecuteScalar(string sql)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private void FillDepartmentInputsFromGrid()
    {
        if (gridDepartments.CurrentRow is null) return;

        txtDeptName.Text = CellValue(gridDepartments, "Назва кафедри");
        txtDeptFaculty.Text = CellValue(gridDepartments, "Факультет");
        txtDeptHead.Text = CellValue(gridDepartments, "Завідувач");
        txtDeptBuilding.Text = CellValue(gridDepartments, "Корпус");
        txtDeptRoom.Text = CellValue(gridDepartments, "Аудиторія");
        txtDeptPhone.Text = CellValue(gridDepartments, "Телефон");
        txtDeptEmail.Text = CellValue(gridDepartments, "Email");
    }

    private void FillTeacherInputsFromGrid()
    {
        if (gridTeachers.CurrentRow is null) return;

        txtTeacherFullName.Text = CellValue(gridTeachers, "ПІБ викладача");
        txtTeacherPosition.Text = CellValue(gridTeachers, "Посада");
        txtTeacherDegree.Text = CellValue(gridTeachers, "Науковий ступінь");
        txtTeacherEmail.Text = CellValue(gridTeachers, "Email");
        txtTeacherPhone.Text = CellValue(gridTeachers, "Телефон");

        SetComboSelectedValue(comboDeptForTeacher, gridTeachers.CurrentRow.Cells["DepartmentId"].Value);
    }

    private void FillDisciplineInputsFromGrid()
    {
        if (gridDisciplines.CurrentRow is null) return;

        txtDisciplineName.Text = CellValue(gridDisciplines, "Дисципліна");

        if (int.TryParse(CellValue(gridDisciplines, "Години"), out int hours))
        {
            numDisciplineHours.Value = Math.Clamp(hours, (int)numDisciplineHours.Minimum, (int)numDisciplineHours.Maximum);
        }

        if (int.TryParse(CellValue(gridDisciplines, "Семестр"), out int semester))
        {
            numDisciplineSemester.Value = Math.Clamp(semester, (int)numDisciplineSemester.Minimum, (int)numDisciplineSemester.Maximum);
        }

        comboControlType.Text = CellValue(gridDisciplines, "Форма контролю");
        SetComboSelectedValue(comboDeptForDiscipline, gridDisciplines.CurrentRow.Cells["DepartmentId"].Value);
    }

    private void ClearDepartmentInputs()
    {
        txtDeptName.Clear();
        txtDeptFaculty.Clear();
        txtDeptHead.Clear();
        txtDeptBuilding.Clear();
        txtDeptRoom.Clear();
        txtDeptPhone.Clear();
        txtDeptEmail.Clear();
        txtDeptName.Focus();
    }

    private void ClearTeacherInputs()
    {
        txtTeacherFullName.Clear();
        txtTeacherPosition.Clear();
        txtTeacherDegree.Clear();
        txtTeacherEmail.Clear();
        txtTeacherPhone.Clear();
        txtTeacherFullName.Focus();
    }

    private void ClearDisciplineInputs()
    {
        txtDisciplineName.Clear();
        numDisciplineHours.Value = 90;
        numDisciplineSemester.Value = 1;
        comboControlType.SelectedIndex = 0;
        txtDisciplineName.Focus();
    }

    private static TableLayoutPanel CreateInputPanel(int rows)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 4,
            RowCount = rows,
            Padding = new Padding(10)
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        for (int i = 0; i < rows; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        return panel;
    }

    private static void AddField(TableLayoutPanel panel, string labelText, Control control, int row, int pairIndex)
    {
        int labelColumn = pairIndex == 0 ? 0 : 2;
        int controlColumn = pairIndex == 0 ? 1 : 3;

        var label = new Label
        {
            Text = labelText,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Padding = new Padding(0, 6, 0, 0)
        };

        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(3, 3, 15, 3);

        panel.Controls.Add(label, labelColumn, row);
        panel.Controls.Add(control, controlColumn, row);
    }

    private static TextBox CreateTextBox()
    {
        return new TextBox
        {
            Width = 260
        };
    }

    private static ComboBox CreateComboBox()
    {
        return new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 260
        };
    }

    private static Button CreateButton(string text)
    {
        return new Button
        {
            Text = text,
            AutoSize = true,
            Height = 32,
            Margin = new Padding(4)
        };
    }

    private static DataGridView CreateGrid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = Color.White
        };
    }

    private static void HideColumn(DataGridView grid, string columnName)
    {
        if (grid.Columns.Contains(columnName))
        {
            grid.Columns[columnName].Visible = false;
        }
    }

    private static int? GetSelectedId(DataGridView grid, string idColumnName)
    {
        if (grid.CurrentRow is null || grid.CurrentRow.IsNewRow) return null;
        if (!grid.Columns.Contains(idColumnName)) return null;

        object? value = grid.CurrentRow.Cells[idColumnName].Value;
        if (value is null || value == DBNull.Value) return null;

        return Convert.ToInt32(value, CultureInfo.InvariantCulture);
    }

    private static int? GetComboId(ComboBox combo)
    {
        if (combo.SelectedValue is null) return null;
        return Convert.ToInt32(combo.SelectedValue, CultureInfo.InvariantCulture);
    }

    private static void SetComboSelectedValue(ComboBox combo, object? value)
    {
        if (value is null || value == DBNull.Value) return;

        long id = Convert.ToInt64(value, CultureInfo.InvariantCulture);

        for (int i = 0; i < combo.Items.Count; i++)
        {
            if (combo.Items[i] is DataRowView row)
            {
                long rowId = Convert.ToInt64(row["DepartmentId"], CultureInfo.InvariantCulture);
                if (rowId == id)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }
    }

    private static string CellValue(DataGridView grid, string columnName)
    {
        if (grid.CurrentRow is null) return "";
        if (!grid.Columns.Contains(columnName)) return "";

        object? value = grid.CurrentRow.Cells[columnName].Value;
        if (value is null || value == DBNull.Value) return "";

        return value.ToString() ?? "";
    }

    private static bool RequireText(TextBox textBox, string fieldName)
    {
        if (!string.IsNullOrWhiteSpace(textBox.Text)) return true;

        MessageBox.Show(
            $"Заповніть поле: {fieldName}.",
            "Перевірка даних",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);

        textBox.Focus();
        return false;
    }

    private static object? DbText(TextBox textBox)
    {
        return string.IsNullOrWhiteSpace(textBox.Text) ? null : textBox.Text.Trim();
    }

    private static SqliteParameter P(string name, object? value)
    {
        return new SqliteParameter(name, value ?? DBNull.Value);
    }

    private static string CsvEscape(object? value)
    {
        string text = Convert.ToString(value, CultureInfo.CurrentCulture) ?? "";

        if (text.Contains(';') || text.Contains('"') || text.Contains('\n') || text.Contains('\r'))
        {
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        return text;
    }
}