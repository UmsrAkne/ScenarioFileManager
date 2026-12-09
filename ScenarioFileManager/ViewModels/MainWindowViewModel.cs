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
        private DelegateCommand<FolderTabViewModel?>? openFolderCommand;

        public MainWindowViewModel(AudioPlayerViewModel audioPlayerViewModel)
        {
            AudioPlayerViewModel = audioPlayerViewModel;
            AppLogger.Info("MainWindowViewModel created");
            Tabs.Add(new NavigationViewModel(audioPlayerViewModel)
            {
                FolderTabViewModels = new ObservableCollection<FolderTabViewModel>
                {
                    new (string.Empty, audioPlayerViewModel),
                    new (string.Empty, audioPlayerViewModel),
                },
            });

            selectedTab = Tabs.First();
            SetDebugData();
        }

        public string Title { get => title; set => SetProperty(ref title, value); }

        public AudioPlayerViewModel AudioPlayerViewModel { get; }

        public ObservableCollection<ITabItemViewModel> Tabs { get; } = new ();

        public ITabItemViewModel SelectedTab { get => selectedTab; set => SetProperty(ref selectedTab, value); }

        public DelegateCommand<FolderTabViewModel?> OpenFolderCommand =>
            openFolderCommand ??= new (item =>
            {
                if (item == null)
                {
                    AppLogger.Warn("FolderItem is null");
                    return;
                }

                OpenFolderTab(item.FullPath);
            });

        private void OpenFolderTab(string folderFullPath)
        {
            // 既に開いているタブがあればそれをアクティブにする（重複オープンを防ぐ場合）
            foreach (var tab in Tabs)
            {
                if (tab is FolderTabViewModel folderTab && folderTab.FullPath == folderFullPath)
                {
                    SelectedTab = folderTab;
                    return;
                }
            }

            // 新規タブを作成して追加し、選択状態（フォーカス）にする
            var newTab = new FolderTabViewModel(folderFullPath, AudioPlayerViewModel);
            Tabs.Add(newTab);
            SelectedTab = newTab;
        }

        [Conditional("DEBUG")]
        private void SetDebugData()
        {
        }
    }
}