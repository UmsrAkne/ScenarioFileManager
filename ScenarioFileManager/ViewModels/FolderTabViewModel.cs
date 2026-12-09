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
                    new ("testFile1"),
                    new ("testFile2"),
                    new ("testFile3"),
                ];

                Header = "Folder tab";

                return;
            }

            var dirInfo = new DirectoryInfo(directoryPath);
            FullPath = dirInfo.FullName;
            Header = dirInfo.Name;
            Files = new ObservableCollection<FileListViewModel>(
                dirInfo.GetFiles().Select(f => new FileListViewModel(f.FullName)));
        }

        public string FullPath { get => fullPath; set => SetProperty(ref fullPath, value); }

        public string Header { get => header; set => SetProperty(ref header, value); }

        public bool CanClose { get; } = true;

        public ObservableCollection<FileListViewModel> Files { get; set; }
    }
}