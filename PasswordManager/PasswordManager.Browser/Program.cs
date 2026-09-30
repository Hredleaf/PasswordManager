internal sealed partial class Program
{
    private static System.Threading.Tasks.Task Main(string[] args)
    {
        return Avalonia.Browser.BrowserAppBuilder.StartBrowserAppAsync(BuildAvaloniaApp(), "out");
    }

    public static Avalonia.AppBuilder BuildAvaloniaApp()
    {
        return Avalonia.AppBuilder.Configure<PasswordManager.App>();
    }
}