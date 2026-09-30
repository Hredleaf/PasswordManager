namespace PasswordManager.Android
{
    [global::Android.App.ApplicationAttribute]
    public class Application : global::Avalonia.Android.AvaloniaAndroidApplication<PasswordManager.App>
    {
        protected Application(nint javaReference, global::Android.Runtime.JniHandleOwnership transfer)
            : base(javaReference, transfer)
        {
        }
    }
}