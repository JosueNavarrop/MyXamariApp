using MyXamariApp.ViewModels;
using Xamarin.Forms;

namespace MyXamariApp.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
            BindingContext = new HomeViewModel();
        }
    }
}
