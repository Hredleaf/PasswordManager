namespace PasswordManager
{
    public partial class App : Avalonia.Application
    {
        public override void Initialize()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (this.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new PasswordManager.Views.MainWindow();
            }
            else if (this.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IActivityApplicationLifetime activity)
            {
                activity.MainViewFactory = () => new PasswordManager.Views.MainView();
            }
            else if (this.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.ISingleViewApplicationLifetime singleView)
            {
                singleView.MainView = new PasswordManager.Views.MainView();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}