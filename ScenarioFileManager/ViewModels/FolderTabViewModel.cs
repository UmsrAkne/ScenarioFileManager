using System.Collections.ObjectModel;
using System.IO;

namespace ScenarioFileManager.ViewModels
{
    public class FolderTabViewModel : BindableBase
    {
        private string fullPath = string.Empty;
        private string header = string.Empty;

        public FolderTabViewModel(string directoryPath)
        {
            var dirInfo = new DirectoryInfo(directoryPath);
            FullPath = dirInfo.FullName;
            Header = dirInfo.Name;
            Files = new ObservableCollection<FileInfo>(dirInfo.GetFiles());
        }

        public string FullPath { get => fullPath; set => SetProperty(ref fullPath, value); }

        public string Header { get => header; set => SetProperty(ref header, value); }

        public ObservableCollection<FileInfo> Files { get; set; }
    }
}