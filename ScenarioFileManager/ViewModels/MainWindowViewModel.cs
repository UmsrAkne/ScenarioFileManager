using System.Collections.ObjectModel;
using System.Diagnostics;
using ScenarioFileManager.Utils;

namespace ScenarioFileManager.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class MainWindowViewModel : BindableBase
    {
        private string title = "ScenarioFileManager";
        private ITabItemViewModel selectedTab;

        public MainWindowViewModel()
        {
            AppLogger.Info("MainWindowViewModel created");
            Tabs.Add(new HomeTabViewModel
                {
                    FolderTabViewModels = new ObservableCollection<FolderTabViewModel>
                    {
                        new (string.Empty),
                        new (string.Empty),
                    },
                });

            SelectedTab = Tabs.First();
            SetDebugData();
        }

        public string Title { get => title; set => SetProperty(ref title, value); }

        public ObservableCollection<ITabItemViewModel> Tabs { get; } = new ();

        public ITabItemViewModel SelectedTab
        {
            get => selectedTab;
            set => SetProperty(ref selectedTab, value);
        }

        [Conditional("DEBUG")]
        private void SetDebugData()
        {
        }
    }
}