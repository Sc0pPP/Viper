using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Viper.Desktop.Services;
using Viper.Desktop.ViewModels;

namespace Viper.Desktop;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var client = new MarketplaceClient();
            var model = new MainViewModel(client);
            var window = new MainWindow { DataContext = model };
            window.Opened += async (_, _) => await model.InitializeAsync();
            desktop.MainWindow = window;
            desktop.Exit += (_, _) => client.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
