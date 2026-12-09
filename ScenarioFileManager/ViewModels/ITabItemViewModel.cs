namespace ScenarioFileManager.ViewModels
{
    public interface ITabItemViewModel
    {
        public string Header { get; set; }

        public bool CanClose { get; }
    }
}