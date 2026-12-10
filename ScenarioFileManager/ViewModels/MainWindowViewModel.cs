using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using ScenarioFileManager.Services;
using ScenarioFileManager.Utils;

namespace ScenarioFileManager.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class MainWindowViewModel : BindableBase
    {
        private readonly ITabService tabService;
        private string title = "ScenarioFileManager";

        public MainWindowViewModel(AudioPlayerViewModel audioPlayerViewModel, ITabService tabService)
        {
            AudioPlayerViewModel = audioPlayerViewModel;
            this.tabService = tabService;

            if (this.tabService is INotifyPropertyChanged notifyPropertyChanged)
            {
                notifyPropertyChanged.PropertyChanged += (sender, args) =>
                {
                    if (args.PropertyName == nameof(ITabService.SelectedTab))
                    {
                        RaisePropertyChanged(nameof(SelectedTab));
                    }
                };
            }

            AppLogger.Info("MainWindowViewModel created");
            tabService.AddTab(new NavigationViewModel(audioPlayerViewModel, tabService)
            {
                FolderTabViewModels = new ObservableCollection<FolderTabViewModel>
                {
                    new (string.Empty, audioPlayerViewModel, tabService),
                    new (string.Empty, audioPlayerViewModel, tabService),
                },
            });

            tabService.SelectedTab = tabService.Tabs.FirstOrDefault();
            SetDebugData();
        }

        public string Title { get => title; set => SetProperty(ref title, value); }

        public AudioPlayerViewModel AudioPlayerViewModel { get; }

        public ITabService TabService => tabService;

        public ObservableCollection<ITabItemViewModel> Tabs => tabService.Tabs;

        public ITabItemViewModel? SelectedTab
        {
            get => tabService.SelectedTab;
            set
            {
                if (tabService.SelectedTab != value)
                {
                    tabService.SelectedTab = value;
                    RaisePropertyChanged();
                }
            }
        }

        [Conditional("DEBUG")]
        private void SetDebugData()
        {
        }
    }
}