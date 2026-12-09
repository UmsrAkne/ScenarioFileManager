using System.Collections.ObjectModel;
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
        }

        public string Title { get => title; set => SetProperty(ref title, value); }

        public ObservableCollection<FolderTabViewModel> Folders { get; set; } = new ();
    }
}