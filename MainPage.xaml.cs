using DormitoryApp.Export;
using DormitoryApp.Models;
using DormitoryApp.Services;
using DormitoryApp.Storage;
using DormitoryApp.Strategies;

namespace DormitoryApp;

public partial class MainPage : ContentPage
{
    private const string AllItems = "(усі)";

    private readonly Dictionary<string, IXmlSearchStrategy> _strategies = new()
    {
        ["SAX (XmlReader)"] = new SaxSearchStrategy(),
        ["DOM (XmlDocument)"] = new DomSearchStrategy(),
        ["LINQ to XML"] = new LinqSearchStrategy()
    };

    private readonly Dictionary<string, IFileStorage> _storages = new()
    {
        ["Локальний диск"] = new LocalFileStorage(),
        ["Google Drive"] = new GoogleDriveStorage()
    };

    private readonly DocumentAnalyzer _analyzer = new(new SaxSearchStrategy());

    private string? _xmlPath;
    private string? _xslPath;
    private string _dormitoryName = "";
    private IReadOnlyList<Student>? _lastResults;

    public MainPage()
    {
        InitializeComponent();

        StoragePicker.ItemsSource = _storages.Keys.ToList();
        StoragePicker.SelectedIndex = 0;
        StrategyPicker.ItemsSource = _strategies.Keys.ToList();
        StrategyPicker.SelectedIndex = 0;

        DateFromPicker.Date = new DateTime(2020, 1, 1);
        DateToPicker.Date = DateTime.Today;

        ProtocolLogger.Instance.EntryWritten += OnLogEntry;
        LogEditor.Text = ProtocolLogger.Instance.ReadAll();

        Loaded += async (_, _) => await LoadBundledFilesAsync();
    }

    private IFileStorage CurrentStorage => _storages[(string)StoragePicker.SelectedItem];


    private async Task LoadBundledFilesAsync()
    {
        try
        {
            string xml = await CopyAssetAsync("dormitory.xml");
            string xsl = await CopyAssetAsync("dormitory.xsl");
            await SetXmlAsync(xml);
            SetXsl(xsl);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка", ex.Message, "OK");
        }
    }

    private static async Task<string> CopyAssetAsync(string name)
    {
        string target = Path.Combine(FileSystem.CacheDirectory, name);
        await using Stream source = await FileSystem.OpenAppPackageFileAsync(name);
        await using var fs = new FileStream(target, FileMode.Create, FileAccess.Write);
        await source.CopyToAsync(fs);
        return target;
    }

    private async Task SetXmlAsync(string path)
    {
        XmlValues values = await Task.Run(() => XmlValuesProvider.Load(path));

        _xmlPath = path;
        _dormitoryName = values.DormitoryName;
        XmlPathLabel.Text = "XML: " + path;

        Fill(FacultyPicker, values.Faculties);
        Fill(DepartmentPicker, values.Departments);
        Fill(CoursePicker, values.Courses);
        Fill(HostelPicker, values.Hostels);

        _lastResults = null;
        OutputEditor.Text = "";
        QueryLabel.Text = "";
        StatusLabel.Text = $"Файл завантажено. Факультетів: {values.Faculties.Count}, " +
                           $"кафедр: {values.Departments.Count}.";
    }

    private void SetXsl(string path)
    {
        _xslPath = path;
        XslPathLabel.Text = "XSL: " + path;
    }

    private static void Fill(Picker picker, List<string> items)
    {
        var list = new List<string> { AllItems };
        list.AddRange(items);
        picker.ItemsSource = list;
        picker.SelectedIndex = 0;
    }

    private async void OnPickXmlClicked(object? sender, EventArgs e)
    {
        try
        {
            string? path = await PickFileAsync(".xml", "Оберіть XML-файл");
            if (path != null) await SetXmlAsync(path);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка", ex.Message, "OK");
        }
    }

    private async void OnPickXslClicked(object? sender, EventArgs e)
    {
        try
        {
            string? path = await PickFileAsync(".xsl", "Оберіть XSL-файл");
            if (path != null) SetXsl(path);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка", ex.Message, "OK");
        }
    }

    private async Task<string?> PickFileAsync(string extension, string title)
    {
        if (CurrentStorage is LocalFileStorage)
        {
            var fileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, new[] { extension } }
            });
            FileResult? picked = await FilePicker.Default.PickAsync(
                new PickOptions { PickerTitle = title, FileTypes = fileType });
            return picked?.FullPath;
        }

        StatusLabel.Text = "Завантаження списку файлів із Google Drive…";
        IReadOnlyList<StorageFile> files = await CurrentStorage.ListAsync(extension);
        if (files.Count == 0)
        {
            await DisplayAlert("Google Drive", $"Файлів {extension} не знайдено.", "OK");
            return null;
        }

        string? chosen = await DisplayActionSheet(
            title, "Скасувати", null, files.Select(f => f.Name).ToArray());
        StorageFile? file = files.FirstOrDefault(f => f.Name == chosen);
        if (file == null) return null;

        string path = await CurrentStorage.DownloadAsync(file, FileSystem.CacheDirectory);
        StatusLabel.Text = $"Файл «{file.Name}» завантажено з Google Drive.";
        return path;
    }


    private SearchCriteria BuildCriteria()
    {
        static string? Selected(Picker p) => p.SelectedIndex > 0 ? p.SelectedItem?.ToString() : null;

        var criteria = new SearchCriteria
        {
            FullName = NameEntry.Text,
            Faculty = Selected(FacultyPicker),
            Department = Selected(DepartmentPicker),
            Hostel = Selected(HostelPicker)
        };
        if (int.TryParse(Selected(CoursePicker), out int course)) criteria.Course = course;
        if (UseDatesCheck.IsChecked)
        {
            criteria.DateFrom = DateFromPicker.Date;
            criteria.DateTo = DateToPicker.Date;
        }
        return criteria;
    }

    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        if (_xmlPath == null)
        {
            await DisplayAlert("Увага", "Спочатку виберіть XML-файл.", "OK");
            return;
        }

        try
        {
            SearchCriteria criteria = BuildCriteria();
            if (UseDatesCheck.IsChecked && DateFromPicker.Date > DateToPicker.Date)
            {
                await DisplayAlert("Увага", "Початкова дата пізніша за кінцеву.", "OK");
                return;
            }

            _analyzer.SetStrategy(_strategies[(string)StrategyPicker.SelectedItem]);
            string xmlPath = _xmlPath;
            _lastResults = await Task.Run(() => _analyzer.Analyze(xmlPath, criteria));

            OutputEditor.Text = ResultFormatter.Format(_lastResults);
            QueryLabel.Text = _analyzer.LastQuery;
            StatusLabel.Text = $"Знайдено записів: {_lastResults.Count}";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка пошуку", ex.Message, "OK");
        }
    }


    private const string DeviceChoice = "На цей пристрій";
    private const string DriveChoice = "На Google Drive";

    private async void OnTransformOpenDriveClicked(object? sender, EventArgs e)
    {
        var creator = new HtmlResultSaverCreator(_xslPath ?? "");

        string previewFolder = Path.Combine(Path.GetTempPath(), "DormitoryApp");
        string? location = await SaveAsync(creator, new LocalFileStorage(previewFolder), requiresXsl: true);
        if (location == null) return;

        try
        {
            await Launcher.Default.OpenAsync(new OpenFileRequest("Результат", new ReadOnlyFile(location)));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Не вдалося відкрити браузер", ex.Message, "OK");
        }

        string? drive = await SaveAsync(creator, _storages["Google Drive"], requiresXsl: true);
        if (drive != null)
            StatusLabel.Text = "Відкрито в браузері та збережено: " + drive;
    }

    private async void OnSaveXmlClicked(object? sender, EventArgs e) =>
        await SaveWithChoiceAsync(new XmlResultSaverCreator(), requiresXsl: false);

    private async void OnSaveHtmlClicked(object? sender, EventArgs e) =>
        await SaveWithChoiceAsync(new HtmlResultSaverCreator(_xslPath ?? ""), requiresXsl: true);

    private async Task SaveWithChoiceAsync(ResultSaverCreator creator, bool requiresXsl)
    {
        string choice = await DisplayActionSheet(
            "Куди зберегти файл?", "Скасувати", null, DeviceChoice, DriveChoice);
        if (choice != DeviceChoice && choice != DriveChoice) return;

        IFileStorage storage = choice == DriveChoice ? _storages["Google Drive"] : _storages["Локальний диск"];
        await SaveAsync(creator, storage, requiresXsl);
    }

    private async Task<string?> SaveAsync(
        ResultSaverCreator creator, IFileStorage storage, bool requiresXsl)
    {
        if (_xmlPath == null)
        {
            await DisplayAlert("Увага", "Спочатку виберіть XML-файл.", "OK");
            return null;
        }
        if (requiresXsl && _xslPath == null)
        {
            await DisplayAlert("Увага", "Спочатку виберіть XSL-файл.", "OK");
            return null;
        }

        try
        {
            IReadOnlyList<Student> data = _lastResults
                ?? new LinqSearchStrategy().Search(_xmlPath, new SearchCriteria());

            string baseName = MakeSafeFileName(FileNameEntry.Text);

            StatusLabel.Text = $"Збереження ({storage.Name})…";
            string location = await creator.SaveAsync(storage, baseName, data, _dormitoryName);
            StatusLabel.Text = "Збережено: " + location;
            return location;
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "";
            await DisplayAlert("Помилка збереження", ex.Message, "OK");
            return null;
        }
    }

    private static string MakeSafeFileName(string? name)
    {
        string result = string.IsNullOrWhiteSpace(name) ? "result" : name.Trim();
        foreach (char c in Path.GetInvalidFileNameChars())
            result = result.Replace(c, '_');
        return result;
    }


    private void OnClearClicked(object? sender, EventArgs e)
    {
        NameEntry.Text = "";
        FacultyPicker.SelectedIndex = 0;
        DepartmentPicker.SelectedIndex = 0;
        CoursePicker.SelectedIndex = 0;
        HostelPicker.SelectedIndex = 0;
        UseDatesCheck.IsChecked = false;
        DateFromPicker.Date = new DateTime(2020, 1, 1);
        DateToPicker.Date = DateTime.Today;

        OutputEditor.Text = "";
        QueryLabel.Text = "";
        StatusLabel.Text = "";
        _lastResults = null;
    }

    private async void OnExitClicked(object? sender, EventArgs e) =>
        await ExitGuard.ConfirmAndQuitAsync();

    private void OnLogEntry(string line) =>
        MainThread.BeginInvokeOnMainThread(() =>
            LogEditor.Text = string.IsNullOrEmpty(LogEditor.Text) ? line : LogEditor.Text + Environment.NewLine + line);
}
