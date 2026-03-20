namespace lab31v18;

public class FileService
{
    private readonly IFileStorage _fileStorage;
    private readonly IVirusScanner _virusScanner;

    // Впровадження залежностей (Dependency Injection) через конструктор
    public FileService(IFileStorage fileStorage, IVirusScanner virusScanner)
    {
        _fileStorage = fileStorage ?? throw new ArgumentNullException(nameof(fileStorage));
        _virusScanner = virusScanner ?? throw new ArgumentNullException(nameof(virusScanner));
    }

    public bool UploadFile(string fileName, byte[] content)
    {
        if (string.IsNullOrWhiteSpace(fileName) || content == null || content.Length == 0)
        {
            return false;
        }

        // Перевіряємо файл на віруси
        if (!_virusScanner.IsSafe(content))
        {
            return false; // Файл містить вірус, завантаження відхилено
        }

        // Зберігаємо файл, якщо він безпечний
        return _fileStorage.SaveFile(fileName, content);
    }

    public byte[]? DownloadFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        return _fileStorage.GetFile(fileName);
    }

    public bool RemoveFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return false;
        }

        return _fileStorage.DeleteFile(fileName);
    }
}