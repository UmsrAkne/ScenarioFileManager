using System.Collections.ObjectModel;
using ScenarioFileManager.Services;
using ScenarioFileManager.Utils;

namespace ScenarioFileManager.ViewModels
{
    public class NavigationViewModel : BindableBase, ITabItemViewModel
    {
        private readonly AudioPlayerViewModel audioPlayerViewModel;
        private readonly ITabService tabService;
        private string folderPath = string.Empty;
        private DelegateCommand? addFolderCommand;
        private DelegateCommand<FolderTabViewModel?>? openFolderCommand;

        public NavigationViewModel(AudioPlayerViewModel audioPlayerViewModel, ITabService tabService)
        {
            this.audioPlayerViewModel = audioPlayerViewModel;
            this.tabService = tabService;
        }

        public string Header { get; set; } = "Navigation Page";

        public bool CanClose { get; } = false;

        public bool IsPinned { get; set; } = true;

        public string? LocationPath { get; set; }

        public bool IsGroupStart { get; set; }

        public ObservableCollection<FolderTabViewModel> FolderTabViewModels { get; set; } = new ();

        public string FolderPath { get => folderPath; set => SetProperty(ref folderPath, value); }

        public DelegateCommand AddFolderCommand =>
            addFolderCommand ??= new DelegateCommand(() =>
            {
                FolderTabViewModels.Add(new FolderTabViewModel(FolderPath, audioPlayerViewModel, tabService));
            });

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
            foreach (var tab in tabService.Tabs)
            {
                if (tab is FolderTabViewModel folderTab && folderTab.FullPath == folderFullPath)
                {
                    tabService.SelectedTab = folderTab;
                    return;
                }
            }

            // 新規タブを作成して追加し、選択状態（フォーカス）にする
            var newTab = new FolderTabViewModel(folderFullPath, audioPlayerViewModel, tabService);
            tabService.AddTab(newTab);
        }
    }
}