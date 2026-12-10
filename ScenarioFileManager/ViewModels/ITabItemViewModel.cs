namespace ScenarioFileManager.ViewModels
{
    public interface ITabItemViewModel
    {
        public string Header { get; set; }

        public bool CanClose { get; }

        public bool IsPinned { get; set; }

        public string? LocationPath { get; set; }

        public bool IsGroupStart { get; set; }
    }
}