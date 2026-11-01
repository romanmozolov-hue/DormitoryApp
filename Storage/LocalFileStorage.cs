namespace DormitoryApp.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _folder;

    public LocalFileStorage(string? folder = null)
    {
        _folder = folder ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DormitoryApp");
    }

    public string Name => "Локальний диск";

    public async Task<string> SaveAsync(string fileName, string mimeType, Stream content)
    {
        Directory.CreateDirectory(_folder);
        string path = Path.Combine(_folder, fileName);
        content.Position = 0;
        await using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        await content.CopyToAsync(fs);
        return path;
    }

    public Task<IReadOnlyList<StorageFile>> ListAsync(string extension)
    {
        Directory.CreateDirectory(_folder);
        IReadOnlyList<StorageFile> files = Directory.GetFiles(_folder, "*" + extension)
            .Select(p => new StorageFile(p, Path.GetFileName(p)))
            .ToList();
        return Task.FromResult(files);
    }

    public Task<string> DownloadAsync(StorageFile file, string localFolder) =>
        Task.FromResult(file.Id); 
}
