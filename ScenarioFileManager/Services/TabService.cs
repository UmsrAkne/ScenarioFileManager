using System.Collections.ObjectModel;
using System.IO;
using ScenarioFileManager.ViewModels;

namespace ScenarioFileManager.Services
{
    public class TabService : BindableBase, ITabService
    {
        private ITabItemViewModel? selectedTab;

        public ObservableCollection<ITabItemViewModel> Tabs { get; } = new ();

        public ITabItemViewModel? SelectedTab { get => selectedTab; set => SetProperty(ref selectedTab, value); }

        /// <summary>
        ///     新しいタブを適切な位置（親ディレクトリの後ろ、または末尾）に追加する
        /// </summary>
        /// <param name="newTab">追加するタブ</param>
        public void AddTab(ITabItemViewModel newTab)
        {
            // ピン留めタブ（ホーム等）は常に先頭付近へ
            if (newTab.IsPinned)
            {
                var pinInsertIndex = 0;
                for (var i = 0; i < Tabs.Count; i++)
                {
                    if (Tabs[i].IsPinned)
                    {
                        pinInsertIndex = i + 1;
                    }
                    else
                    {
                        break;
                    }
                }

                Tabs.Insert(pinInsertIndex, newTab);
                return;
            }

            // フォルダーパスを持たない通常のタブは末尾に追加
            if (string.IsNullOrEmpty(newTab.LocationPath))
            {
                Tabs.Add(newTab);
                UpdateGroupStartFlags();
                return;
            }

            // 親ディレクトリ、またはサブディレクトリ関係にあるタブの後ろを探す
            var targetIndex = FindBestInsertIndex(newTab.LocationPath);
            if (targetIndex >= 0 && targetIndex <= Tabs.Count)
            {
                Tabs.Insert(targetIndex, newTab);
            }
            else
            {
                Tabs.Add(newTab);
            }

            UpdateGroupStartFlags();
        }

        public void RemoveTab(ITabItemViewModel tab)
        {
            Tabs.Remove(tab);
        }

        private static string NormalizePath(string path)
        {
            return path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                   + Path.DirectorySeparatorChar;
        }

        private int FindBestInsertIndex(string newPath)
        {
            var normalizedNewPath = NormalizePath(newPath);
            var lastMatchingIndex = -1;

            for (var i = 0; i < Tabs.Count; i++)
            {
                var item = Tabs[i];
                if (item.LocationPath == null)
                {
                    continue;
                }

                var existingPath = NormalizePath(item.LocationPath);

                // 1. 既存タブが親ディレクトリである場合
                // 2. 既存タブ自身も同一の親を持つ兄弟ディレクトリである場合
                if (normalizedNewPath.StartsWith(existingPath, StringComparison.OrdinalIgnoreCase)
                    || existingPath.StartsWith(normalizedNewPath, StringComparison.OrdinalIgnoreCase))
                {
                    lastMatchingIndex = i;
                }
            }

            // 親や関連フォルダーが見つかった場合、その直後 (lastMatchingIndex + 1) を挿入位置にする
            if (lastMatchingIndex != -1)
            {
                return lastMatchingIndex + 1;
            }

            // 見つからなければ末尾
            return Tabs.Count;
        }

        private void UpdateGroupStartFlags()
        {
            for (var i = 0; i < Tabs.Count; i++)
            {
                var current = Tabs[i];

                // 1番目のタブ（先頭）は余白不要
                if (i == 0)
                {
                    current.IsGroupStart = false;
                    continue;
                }

                var previous = Tabs[i - 1];

                // ホームなどピン留めタブの直後は余白を空ける
                if (previous.IsPinned && !current.IsPinned)
                {
                    current.IsGroupStart = true;
                    continue;
                }

                // どちらかがパスを持たない場合は別グループ
                if (string.IsNullOrEmpty(current.LocationPath) || string.IsNullOrEmpty(previous.LocationPath))
                {
                    current.IsGroupStart = true;
                    continue;
                }

                // 前のタブが親ディレクトリ（前方一致）かどうかを判定
                var prevPath = previous.LocationPath.TrimEnd('\\', '/') + "\\";
                var currPath = current.LocationPath.TrimEnd('\\', '/') + "\\";

                var isChild = currPath.StartsWith(prevPath, StringComparison.OrdinalIgnoreCase);

                // 前のタブの子でなければ「新しい親（グループ開始）」なので余白フラグを true にする
                current.IsGroupStart = !isChild;
            }
        }
    }
}