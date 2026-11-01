using DormitoryApp.Models;
using DormitoryApp.Services;

namespace DormitoryApp.Export;

/// <summary>Конкретний продукт: зберігає відфільтрований фрагмент у форматі XML.</summary>
public class XmlResultSaver : IResultSaver
{
    public string Extension => ".xml";
    public string MimeType => "application/xml";
    public EventType LogType => EventType.Saving;

    public string LogText(string fileName) => $"Збережено відфільтрований фрагмент у файл {fileName}";

    public void Write(Stream output, IReadOnlyList<Student> students, string dormitoryName)
    {
        var doc = FilteredXmlBuilder.Build(students, dormitoryName);
        doc.Save(output);
    }
}

/// <summary>Конкретний creator для XML.</summary>
public class XmlResultSaverCreator : ResultSaverCreator
{
    protected override IResultSaver CreateSaver() => new XmlResultSaver();
}
