using System.Reflection.Metadata.Ecma335;

public enum FileCategory
{
  Image,
  Document,
  Audio,
  Other
}

public static class FileTypeClassifier
{
  public static FileCategory GetCategory(string? fileName)
  {
    if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name is null or blank", fileName);
    string ext = fileName.Contains('.') ? fileName.Split(".")[1].ToLower() : "";
    string[] images = ["jpg", "jpeg", "png", "gif"];
    string[] docs = ["pdf", "docx", "txt"];
    string[] audios = ["wav", "mp3"];
    if (images.Contains(ext)) return FileCategory.Image;
    if (docs.Contains(ext)) return FileCategory.Document;
    if (audios.Contains(ext)) return FileCategory.Audio;
    return FileCategory.Other;
  }
}