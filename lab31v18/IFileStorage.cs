namespace lab31v18;

public interface IFileStorage
{
    bool SaveFile(string fileName, byte[] content);
    byte[]? GetFile(string fileName);
    bool DeleteFile(string fileName);
}