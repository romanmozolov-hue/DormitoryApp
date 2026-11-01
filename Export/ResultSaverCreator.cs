using DormitoryApp.Models;
using DormitoryApp.Services;
using DormitoryApp.Storage;

namespace DormitoryApp.Export;

/// <summary>Продукт шаблону «Фабричний метод»: об'єкт, що записує дані у конкретному форматі.</summary>
public interface IResultSaver
{
    string Extension { get; }
    string MimeType { get; }

    /// <summary>Тип події протоколу: HTML — «Трансформація», XML — «Збереження».</summary>
    EventType LogType { get; }

    string LogText(string fileName);

    void Write(Stream output, IReadOnlyList<Student> students, string dormitoryName);
}

/// <summary>
/// Базовий клас (Creator) шаблону «Фабричний метод».
/// Містить спільний код роботи з файлом (підготовка вмісту, відправка у сховище, протокол),
/// а створення конкретного збирача (XML чи HTML) делегує підкласам через CreateSaver().
/// </summary>
public abstract class ResultSaverCreator
{
    /// <summary>Фабричний метод: підкласи повертають конкретний IResultSaver.</summary>
    protected abstract IResultSaver CreateSaver();

    public async Task<string> SaveAsync(
        IFileStorage storage, string baseName, IReadOnlyList<Student> students, string dormitoryName)
    {
        IResultSaver saver = CreateSaver();
        string fileName = baseName + saver.Extension;

        // Спільний код: формуємо файл у потоці й передаємо у сховище (Google Drive / диск)
        using var buffer = new MemoryStream();
        saver.Write(buffer, students, dormitoryName);
        buffer.Position = 0;

        string location = await storage.SaveAsync(fileName, saver.MimeType, buffer);

        ProtocolLogger.Instance.Log(saver.LogType, $"{saver.LogText(fileName)} ({location})");
        return location;
    }
}
