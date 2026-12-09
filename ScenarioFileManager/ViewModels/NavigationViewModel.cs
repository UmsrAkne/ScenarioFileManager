using System.Collections.ObjectModel;

namespace ScenarioFileManager.ViewModels
{
    public class NavigationViewModel : BindableBase, ITabItemViewModel
    {
        public string Header { get; set; } = "Navigation Page";

        public bool CanClose { get; } = false;

        public ObservableCollection<FolderTabViewModel> FolderTabViewModels { get; set; } = new ();
    }
}