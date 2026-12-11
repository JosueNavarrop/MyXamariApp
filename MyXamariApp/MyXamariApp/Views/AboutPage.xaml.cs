using MyXamariApp.ViewModels;
using Xamarin.Forms;

namespace MyXamariApp.Views
{
    public partial class AboutPage : ContentPage
    {
        public AboutPage()
        {
            InitializeComponent();
            BindingContext = new AboutViewModel();
        }
    }
}
