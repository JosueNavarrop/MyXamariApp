using MyXamariApp.ViewModels;
using Xamarin.Forms;

namespace MyXamariApp.Views
{
    public partial class HistoryPage : ContentPage
    {
        private readonly HistoryViewModel viewModel;

        public HistoryPage()
        {
            InitializeComponent();
            BindingContext = viewModel = new HistoryViewModel();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.InitializeAsync();
        }
    }
}
