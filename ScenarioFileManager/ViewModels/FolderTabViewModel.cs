using System.Collections.ObjectModel;
using System.IO;
using ScenarioFileManager.Utils;

namespace ScenarioFileManager.ViewModels
{
    public class FolderTabViewModel : BindableBase, ITabItemViewModel
    {
        private string fullPath = string.Empty;
        private string header = string.Empty;

        public FolderTabViewModel(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                AppLogger.Info("FolderTabViewModel created with empty directory path");
                Files =
                [
                    new FileInfo("testFile1"),
                    new FileInfo("testFile2"),
                    new FileInfo("testFile3"),
                ];

                Header = "Folder tab";

                return;
            }

            var dirInfo = new DirectoryInfo(directoryPath);
            FullPath = dirInfo.FullName;
            Header = dirInfo.Name;
            Files = new ObservableCollection<FileInfo>(dirInfo.GetFiles());
        }

        public string FullPath { get => fullPath; set => SetProperty(ref fullPath, value); }

        public string Header { get => header; set => SetProperty(ref header, value); }

        public bool CanClose { get; } = true;

        public ObservableCollection<FileInfo> Files { get; set; }
    }
}