using System;
using MyXamariApp.ViewModels;
using Xamarin.Forms;

namespace MyXamariApp.Views
{
    public partial class MediaPage : ContentPage
    {
        private readonly MediaViewModel viewModel;

        public MediaPage()
        {
            InitializeComponent();
            BindingContext = viewModel = new MediaViewModel();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.LoadVideoAsync();
        }

        // Pausa el video al cambiar de pestaña para que no siga sonando de fondo
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            Player.Pause();
        }

        // Los botones controlan el reproductor directamente (es lógica de la vista)
        private void OnPlayClicked(object sender, EventArgs e) => Player.Play();
        private void OnPauseClicked(object sender, EventArgs e) => Player.Pause();
        private void OnStopClicked(object sender, EventArgs e) => Player.Stop();
    }
}
