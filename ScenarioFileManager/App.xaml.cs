using System.Windows;
using Prism.DryIoc;
using Prism.Ioc;
using ScenarioFileManager.ViewModels;
using ScenarioFileManager.Views;

namespace ScenarioFileManager;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App
{
    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterSingleton<AudioPlayerViewModel>();
    }

    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }
}