using System;
using System.Reflection;
using Xunit;

public class FileTypeClassifierTests
{
  [Theory]
  [InlineData("holiday.jpg", FileCategory.Image)]
  [InlineData("report.pdf", FileCategory.Document)]
  [InlineData("recording.wav", FileCategory.Audio)]
  [InlineData("PHOTO.PNG", FileCategory.Image)]
  [InlineData("archive.zip", FileCategory.Other)]
  [InlineData("README", FileCategory.Other)]
  public void GetCategory_ValidInputs_ReturnFileType(string fileName, FileCategory category)
  {
    Assert.Equal(FileTypeClassifier.GetCategory(fileName), category);
  }

  [Fact]
  public void GetCategory_NullInput_ThrowsArgumentException()
  {
    Assert.Throws<ArgumentException>(() => FileTypeClassifier.GetCategory(null));
  }
}