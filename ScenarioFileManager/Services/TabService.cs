using System.Collections.ObjectModel;
using ScenarioFileManager.ViewModels;

namespace ScenarioFileManager.Services
{
    public class TabService : BindableBase, ITabService
    {
        private ITabItemViewModel? selectedTab;

        public ObservableCollection<ITabItemViewModel> Tabs { get; } = new ();

        public ITabItemViewModel? SelectedTab
        {
            get => selectedTab;
            set => SetProperty(ref selectedTab, value);
        }

        public void AddTab(ITabItemViewModel tab)
        {
            Tabs.Add(tab);
            SelectedTab = tab;
        }

        public void RemoveTab(ITabItemViewModel tab)
        {
            Tabs.Remove(tab);
        }
    }
}
