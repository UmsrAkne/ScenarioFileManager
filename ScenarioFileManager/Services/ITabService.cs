using System.Collections.ObjectModel;
using ScenarioFileManager.ViewModels;

namespace ScenarioFileManager.Services
{
    public interface ITabService
    {
        ObservableCollection<ITabItemViewModel> Tabs { get; }

        ITabItemViewModel? SelectedTab { get; set; }

        void AddTab(ITabItemViewModel tab);

        void RemoveTab(ITabItemViewModel tab);
    }
}
