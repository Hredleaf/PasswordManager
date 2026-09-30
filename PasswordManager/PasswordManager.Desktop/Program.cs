namespace PasswordManager.Desktop
{
    sealed class Program
    {
        [System.STAThreadAttribute]
        public static void Main(string[] args)
        {
            Avalonia.ClassicDesktopStyleApplicationLifetimeExtensions.StartWithClassicDesktopLifetime(BuildAvaloniaApp(), args);
        }

        public static Avalonia.AppBuilder BuildAvaloniaApp()
        {
            return Avalonia.AppBuilderDesktopExtensions.UsePlatformDetect(Avalonia.AppBuilder.Configure<PasswordManager.App>());
        }
    }
}