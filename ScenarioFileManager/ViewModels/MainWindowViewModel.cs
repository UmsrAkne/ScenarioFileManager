using System.Collections.ObjectModel;
using System.Diagnostics;
using ScenarioFileManager.Services;
using ScenarioFileManager.Utils;

namespace ScenarioFileManager.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class MainWindowViewModel : BindableBase
    {
        private string title = "ScenarioFileManager";

        public MainWindowViewModel(AudioPlayerViewModel audioPlayerViewModel, ITabService tabService)
        {
            AudioPlayerViewModel = audioPlayerViewModel;
            TabService = tabService;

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

        public ITabService TabService { get; }

        [Conditional("DEBUG")]
        private void SetDebugData()
        {
            var user = Environment.UserName;
            var parentTestPath = $@"C:\Users\{user}\Desktop\myFiles\Tests\RiderProjects\ScenarioFileManager\parent";
            var childTestPath = $@"C:\Users\{user}\Desktop\myFiles\Tests\RiderProjects\ScenarioFileManager\parent\images";
            var testPath2 = $@"C:\Users\{user}\Desktop\myFiles\Tests\RiderProjects\ScenarioFileManager\sounds";

            TabService.AddTab(new FolderTabViewModel(parentTestPath, AudioPlayerViewModel, TabService));
            TabService.AddTab(new FolderTabViewModel(testPath2, AudioPlayerViewModel, TabService));
            TabService.AddTab(new FolderTabViewModel(childTestPath, AudioPlayerViewModel, TabService));

            TabService.SelectedTab = TabService.Tabs.FirstOrDefault();
        }
    }
}