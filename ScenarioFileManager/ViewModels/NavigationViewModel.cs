using System.Collections.ObjectModel;

namespace ScenarioFileManager.ViewModels
{
    public class NavigationViewModel : BindableBase, ITabItemViewModel
    {
        private readonly AudioPlayerViewModel audioPlayerViewModel;
        private string folderPath = string.Empty;
        private DelegateCommand? addFolderCommand;

        public NavigationViewModel(AudioPlayerViewModel audioPlayerViewModel)
        {
            this.audioPlayerViewModel = audioPlayerViewModel;
        }

        public string Header { get; set; } = "Navigation Page";

        public bool CanClose { get; } = false;

        public ObservableCollection<FolderTabViewModel> FolderTabViewModels { get; set; } = new ();

        public string FolderPath { get => folderPath; set => SetProperty(ref folderPath, value); }

        public DelegateCommand AddFolderCommand =>
            addFolderCommand ??= new DelegateCommand(() =>
            {
                FolderTabViewModels.Add(new FolderTabViewModel(FolderPath, audioPlayerViewModel));
            });
    }
}