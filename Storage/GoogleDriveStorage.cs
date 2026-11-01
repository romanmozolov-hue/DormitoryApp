using Google.Apis.Auth.OAuth2;
using Google.Apis.Download;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Upload;
using Google.Apis.Util.Store;

namespace DormitoryApp.Storage;

public class GoogleDriveStorage : IFileStorage
{
    private static readonly string[] Scopes = { DriveService.Scope.Drive };
    private DriveService? _service;

    public string Name => "Google Drive";

    private async Task<DriveService> GetServiceAsync()
    {
        if (_service != null) return _service;

        string secretsPath = Path.Combine(AppContext.BaseDirectory, "credentials.json");
        if (!System.IO.File.Exists(secretsPath))
            throw new FileNotFoundException(
                "Не знайдено credentials.json. Створіть OAuth-клієнт Google (Desktop app) " +
                "і покладіть файл поруч із застосунком (докладніше — у README.md).", secretsPath);

        string tokenFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DormitoryApp", "drive-token");

        await using var stream = new FileStream(secretsPath, FileMode.Open, FileAccess.Read);
        UserCredential credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
            stream, Scopes, "user", CancellationToken.None, new FileDataStore(tokenFolder, true));

        _service = new DriveService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName = "DormitoryApp"
        });
        return _service;
    }

    public async Task<string> SaveAsync(string fileName, string mimeType, Stream content)
    {
        DriveService service = await GetServiceAsync();
        content.Position = 0;

        var metadata = new Google.Apis.Drive.v3.Data.File { Name = fileName };
        FilesResource.CreateMediaUpload request = service.Files.Create(metadata, content, mimeType);
        request.Fields = "id, name";

        IUploadProgress progress = await request.UploadAsync();
        if (progress.Status != UploadStatus.Completed)
            throw progress.Exception ?? new IOException("Не вдалося завантажити файл на Google Drive.");

        return $"Google Drive: {request.ResponseBody.Name} (id: {request.ResponseBody.Id})";
    }

    public async Task<IReadOnlyList<StorageFile>> ListAsync(string extension)
    {
        DriveService service = await GetServiceAsync();

        FilesResource.ListRequest request = service.Files.List();
        request.Q = "trashed = false";
        request.Fields = "files(id, name)";
        request.OrderBy = "modifiedTime desc";
        request.PageSize = 200;

        var response = await request.ExecuteAsync();
        return response.Files
            .Where(f => f.Name != null && f.Name.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            .Select(f => new StorageFile(f.Id, f.Name))
            .ToList();
    }

    public async Task<string> DownloadAsync(StorageFile file, string localFolder)
    {
        DriveService service = await GetServiceAsync();
        Directory.CreateDirectory(localFolder);
        string path = Path.Combine(localFolder, file.Name);

        await using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        IDownloadProgress progress = await service.Files.Get(file.Id).DownloadAsync(fs);
        if (progress.Status != DownloadStatus.Completed)
            throw progress.Exception ?? new IOException("Не вдалося завантажити файл із Google Drive.");
        return path;
    }
}
