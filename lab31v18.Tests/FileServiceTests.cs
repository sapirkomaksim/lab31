using Moq;
using Xunit;
using lab31v18;

namespace lab31v18.Tests;

public class FileServiceTests
{
    private readonly Mock<IFileStorage> _fileStorageMock;
    private readonly Mock<IVirusScanner> _virusScannerMock;
    private readonly FileService _fileService;

    public FileServiceTests()
    {
        // Ініціалізуємо Mock-об'єкти
        _fileStorageMock = new Mock<IFileStorage>();
        _virusScannerMock = new Mock<IVirusScanner>();

        // Створюємо екземпляр сервісу, передаючи йому Mock-об'єкти
        _fileService = new FileService(_fileStorageMock.Object, _virusScannerMock.Object);
    }

    // Тест 1: Якщо файл безпечний, він має зберігатися у сховищі
    [Fact]
    public void UploadFile_WhenFileIsSafe_ShouldCallSaveFile()
    {
        // Arrange
        var content = new byte[] { 1, 2, 3 };
        var fileName = "test.txt";

        _virusScannerMock.Setup(vs => vs.IsSafe(content)).Returns(true); // Налаштування (Setup)
        _fileStorageMock.Setup(fs => fs.SaveFile(fileName, content)).Returns(true);

        // Act
        _fileService.UploadFile(fileName, content);

        // Assert
        // Перевірка (Verify), що метод SaveFile був викликаний рівно 1 раз
        _fileStorageMock.Verify(fs => fs.SaveFile(fileName, content), Times.Once);
    }

    // Тест 2: Якщо файл безпечний і успішно збережений, метод має повернути true
    [Fact]
    public void UploadFile_WhenFileIsSafeAndSaved_ShouldReturnTrue()
    {
        // Arrange
        var content = new byte[] { 1, 2, 3 };
        _virusScannerMock.Setup(vs => vs.IsSafe(It.IsAny<byte[]>())).Returns(true);
        _fileStorageMock.Setup(fs => fs.SaveFile(It.IsAny<string>(), It.IsAny<byte[]>())).Returns(true);

        // Act
        var result = _fileService.UploadFile("document.pdf", content);

        // Assert
        Assert.True(result);
    }

    // Тест 3: Якщо знайдено вірус, метод збереження (SaveFile) НЕ повинен викликатися
    [Fact]
    public void UploadFile_WhenVirusDetected_ShouldNotCallSaveFile()
    {
        // Arrange
        var content = new byte[] { 9, 9, 9 }; // "заражений" вміст
        _virusScannerMock.Setup(vs => vs.IsSafe(content)).Returns(false); // Налаштовуємо на повернення false

        // Act
        _fileService.UploadFile("virus.exe", content);

        // Assert
        _fileStorageMock.Verify(fs => fs.SaveFile(It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
    }

    // Тест 4: Якщо знайдено вірус, метод UploadFile має повернути false
    [Fact]
    public void UploadFile_WhenVirusDetected_ShouldReturnFalse()
    {
        // Arrange
        var content = new byte[] { 9, 9, 9 };
        _virusScannerMock.Setup(vs => vs.IsSafe(content)).Returns(false);

        // Act
        var result = _fileService.UploadFile("virus.exe", content);

        // Assert
        Assert.False(result);
    }

    // Тест 5: Якщо файл існує у сховищі, DownloadFile має повернути його вміст
    [Fact]
    public void DownloadFile_WhenFileExists_ShouldReturnContent()
    {
        // Arrange
        var expectedContent = new byte[] { 10, 20, 30 };
        var fileName = "data.bin";
        _fileStorageMock.Setup(fs => fs.GetFile(fileName)).Returns(expectedContent);

        // Act
        var result = _fileService.DownloadFile(fileName);

        // Assert
        Assert.Equal(expectedContent, result);
        _fileStorageMock.Verify(fs => fs.GetFile(fileName), Times.Once);
    }

    // Тест 6: Якщо файлу немає, DownloadFile має повернути null
    [Fact]
    public void DownloadFile_WhenFileDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var fileName = "missing.txt";
        _fileStorageMock.Setup(fs => fs.GetFile(fileName)).Returns((byte[]?)null);

        // Act
        var result = _fileService.DownloadFile(fileName);

        // Assert
        Assert.Null(result);
    }

    // Тест 7: Успішне видалення файлу викликає DeleteFile і повертає true
    [Fact]
    public void RemoveFile_WhenDeletionSuccessful_ShouldReturnTrue()
    {
        // Arrange
        var fileName = "old_report.docx";
        _fileStorageMock.Setup(fs => fs.DeleteFile(fileName)).Returns(true);

        // Act
        var result = _fileService.RemoveFile(fileName);

        // Assert
        Assert.True(result);
        _fileStorageMock.Verify(fs => fs.DeleteFile(fileName), Times.Once);
    }

    // Тест 8: Якщо видалити файл не вдалося (наприклад, його немає), повертається false
    [Fact]
    public void RemoveFile_WhenDeletionFails_ShouldReturnFalse()
    {
        // Arrange
        var fileName = "ghost_file.txt";
        _fileStorageMock.Setup(fs => fs.DeleteFile(fileName)).Returns(false);

        // Act
        var result = _fileService.RemoveFile(fileName);

        // Assert
        Assert.False(result);
        _fileStorageMock.Verify(fs => fs.DeleteFile(fileName), Times.Once);
    }
}
