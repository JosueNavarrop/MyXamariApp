using System.IO;
using System.Threading.Tasks;
using Xamarin.CommunityToolkit.Core;
using Xamarin.Essentials;

namespace MyXamariApp.ViewModels
{
    /// <summary>
    /// Prepara el video que se reproduce en la pantalla Multimedia.
    /// El video viene dentro de la app (recurso incrustado) y se copia a la
    /// carpeta de caché del teléfono para que el reproductor lo pueda abrir.
    /// </summary>
    public class MediaViewModel : BaseViewModel
    {
        private const string VideoFileName = "nubes.webm";
        private const string VideoResourceName = "MyXamariApp.Resources.Video.nubes.webm";

        private MediaSource videoSource;
        public MediaSource VideoSource { get => videoSource; set => SetProperty(ref videoSource, value); }

        public string VideoTitle => "Nubes en movimiento (timelapse)";
        public string VideoDescription =>
            "Video en cámara rápida de nubes moviéndose al atardecer. " +
            "Muestra cómo el viento desplaza las nubes y cómo cambia el cielo en pocos minutos.";
        public string VideoCredits =>
            "Autor: Stefan von Halenbach · Licencia: dominio público · Fuente: Wikimedia Commons";

        public MediaViewModel()
        {
            Title = "Multimedia";
        }

        public async Task LoadVideoAsync()
        {
            if (VideoSource != null)
                return;

            string path = await GetLocalVideoPathAsync();
            VideoSource = MediaSource.FromFile(path);
        }

        private static async Task<string> GetLocalVideoPathAsync()
        {
            string path = Path.Combine(FileSystem.CacheDirectory, VideoFileName);
            if (File.Exists(path))
                return path;

            // Se escribe primero en un archivo temporal para no dejar un video a medias
            string tempPath = path + ".tmp";
            using (var resource = typeof(MediaViewModel).Assembly.GetManifestResourceStream(VideoResourceName))
            using (var file = File.Create(tempPath))
            {
                await resource.CopyToAsync(file);
            }
            File.Move(tempPath, path);
            return path;
        }
    }
}
