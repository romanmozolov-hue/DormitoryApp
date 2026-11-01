namespace DormitoryApp.Storage;

public record StorageFile(string Id, string Name);

public interface IFileStorage
{
    string Name { get; }

    Task<string> SaveAsync(string fileName, string mimeType, Stream content);

    Task<IReadOnlyList<StorageFile>> ListAsync(string extension);

    Task<string> DownloadAsync(StorageFile file, string localFolder);
}
