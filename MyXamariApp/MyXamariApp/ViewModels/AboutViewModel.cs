using Xamarin.Essentials;

namespace MyXamariApp.ViewModels
{
    public class AboutViewModel : BaseViewModel
    {
        public string AppName => "Mi Clima";
        public string Version => $"Versión {AppInfo.VersionString}";

        public AboutViewModel()
        {
            Title = "Acerca de";
        }
    }
}
