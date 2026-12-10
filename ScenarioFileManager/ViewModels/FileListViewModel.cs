using System.IO;

namespace ScenarioFileManager.ViewModels
{
    public class FileListViewModel
    {
        public FileListViewModel(string filePath)
        {
            FileInfo = new FileInfo(filePath);
        }

        public FileInfo FileInfo { get; set; }
    }
}