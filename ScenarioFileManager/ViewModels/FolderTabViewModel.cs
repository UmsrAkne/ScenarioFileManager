using System.Collections.ObjectModel;
using System.IO;
using ScenarioFileManager.Services;
using ScenarioFileManager.Utils;

namespace ScenarioFileManager.ViewModels
{
    public class FolderTabViewModel : BindableBase, ITabItemViewModel
    {
        private readonly AudioPlayerViewModel audioPlayerViewModel;
        private readonly ITabService tabService;
        private string fullPath = string.Empty;
        private string header = string.Empty;
        private DelegateCommand<FileListViewModel?>? playAudioCommand;

        public FolderTabViewModel(AudioPlayerViewModel audioPlayerViewModel, ITabService tabService)
            : this(string.Empty, audioPlayerViewModel, tabService)
        {
        }

        public FolderTabViewModel(string directoryPath, AudioPlayerViewModel audioPlayerViewModel, ITabService tabService)
        {
            this.audioPlayerViewModel = audioPlayerViewModel;
            this.tabService = tabService;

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
            LocationPath = dirInfo.FullName;
            Files = new ObservableCollection<FileListViewModel>(
                dirInfo.GetFiles().Select(f => new FileListViewModel(f.FullName)));
        }

        public string FullPath { get => fullPath; set => SetProperty(ref fullPath, value); }

        public string Header { get => header; set => SetProperty(ref header, value); }

        public bool CanClose { get; } = true;

        public bool IsPinned { get; set; }

        public string? LocationPath { get; set; }

        public bool IsGroupStart { get; set; }

        public ObservableCollection<FileListViewModel> Files { get; set; }

        public DelegateCommand<FileListViewModel?> PlayAudioCommand =>
            playAudioCommand ??= new DelegateCommand<FileListViewModel?>(ExecutePlayAudio);

        private void ExecutePlayAudio(FileListViewModel? fileItem)
        {
            if (fileItem == null)
            {
                return;
            }

            var extension = Path.GetExtension(fileItem.FileInfo.FullName).ToLowerInvariant();
            if (extension is ".wav" or ".mp3" or ".ogg")
            {
                audioPlayerViewModel.Play(fileItem.FileInfo.FullName);
            }
        }
    }
}