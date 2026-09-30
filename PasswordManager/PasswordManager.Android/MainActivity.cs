namespace PasswordManager.Android
{
    [global::Android.App.ActivityAttribute(
        Label = "PasswordManager",
        Theme = "@style/MyTheme.NoActionBar",
        MainLauncher = true,
        ConfigurationChanges = global::Android.Content.PM.ConfigChanges.Orientation | global::Android.Content.PM.ConfigChanges.ScreenSize | global::Android.Content.PM.ConfigChanges.UiMode)]
    public class MainActivity : global::Avalonia.Android.AvaloniaMainActivity
    {
    }
}