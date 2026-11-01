using DormitoryApp.Models;
using DormitoryApp.Services;

namespace DormitoryApp.Export;

public class HtmlResultSaver : IResultSaver
{
    private readonly string _xslPath;

    public HtmlResultSaver(string xslPath) => _xslPath = xslPath;

    public string Extension => ".html";
    public string MimeType => "text/html";
    public EventType LogType => EventType.Transformation;

    public string LogText(string fileName) => $"Збережено у файл {fileName}";

    public void Write(Stream output, IReadOnlyList<Student> students, string dormitoryName)
    {
        var doc = FilteredXmlBuilder.Build(students, dormitoryName);
        XmlTransformService.TransformToHtml(doc, _xslPath, output);
    }
}

public class HtmlResultSaverCreator : ResultSaverCreator
{
    private readonly string _xslPath;

    public HtmlResultSaverCreator(string xslPath) => _xslPath = xslPath;

    protected override IResultSaver CreateSaver() => new HtmlResultSaver(_xslPath);
}
