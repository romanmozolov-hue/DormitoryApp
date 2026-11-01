using System.Text;

namespace DormitoryApp.Services;

public enum EventType
{
    Filtering,       
    Transformation,  
    Saving           
}

public sealed class ProtocolLogger
{
    private static readonly Lazy<ProtocolLogger> LazyInstance = new(() => new ProtocolLogger());
    private readonly object _sync = new();

    public static ProtocolLogger Instance => LazyInstance.Value;

    public string LogFilePath { get; }

    public event Action<string>? EntryWritten;

    private ProtocolLogger()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DormitoryApp");
        Directory.CreateDirectory(folder);
        LogFilePath = Path.Combine(folder, "protocol.log");
    }

    public void Log(EventType type, string message)
    {
        string line = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} {Title(type)}. {message}";
        lock (_sync)
        {
            File.AppendAllText(LogFilePath, line + Environment.NewLine, Encoding.UTF8);
        }
        EntryWritten?.Invoke(line);
    }

    public string ReadAll()
    {
        lock (_sync)
        {
            return File.Exists(LogFilePath) ? File.ReadAllText(LogFilePath, Encoding.UTF8) : "";
        }
    }

    private static string Title(EventType type) => type switch
    {
        EventType.Filtering => "Фільтрація",
        EventType.Transformation => "Трансформація",
        EventType.Saving => "Збереження",
        _ => "Подія"
    };
}
