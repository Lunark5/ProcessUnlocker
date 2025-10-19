using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ProcessUnlocker.ViewModels;
using ProcessUnlocker.Views;

namespace ProcessUnlocker;

public class App : Application
{
    public const int Width = 700;
    public const int Height = 400;
    public static TopLevel TopLevel { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainView
            {
                DataContext = new MainWindowViewModel()
            };

            TopLevel = TopLevel.GetTopLevel(desktop.MainWindow);
        }

        base.OnFrameworkInitializationCompleted();
    }
}