using Avalonia.Controls;

namespace ProcessUnlocker.Views;

public partial class MainView : Window
{
    public MainView()
    {
        Width = App.Width;
        Height = App.Height;

        InitializeComponent();
    }
}