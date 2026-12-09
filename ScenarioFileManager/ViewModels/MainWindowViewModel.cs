using System.Collections.ObjectModel;
using System.Diagnostics;
using ScenarioFileManager.Utils;

namespace ScenarioFileManager.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class MainWindowViewModel : BindableBase
    {
        private string title = "ScenarioFileManager";

        public MainWindowViewModel()
        {
            AppLogger.Info("MainWindowViewModel created");
            SetDebugData();
        }

        public string Title { get => title; set => SetProperty(ref title, value); }

        public ObservableCollection<FolderTabViewModel> Folders { get; set; } = new ();

        public ObservableCollection<FolderTabViewModel> FolderTabs { get; } = new ();

        [Conditional("DEBUG")]
        private void SetDebugData()
        {
            FolderTabs.Add(new FolderTabViewModel(string.Empty));
            FolderTabs.Add(new FolderTabViewModel(string.Empty));
        }
    }
}