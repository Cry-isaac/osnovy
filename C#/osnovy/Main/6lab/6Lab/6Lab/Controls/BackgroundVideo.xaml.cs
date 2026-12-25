using System.IO;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace _6Lab.Controls
{
    public partial class BackgroundVideo : UserControl
    {
        private const string VideoFileName = "gextyk.mp4";

        private bool _mediaReady;

        public BackgroundVideo()
        {
            InitializeComponent();
        }

        private static bool IsInDesignMode()
        {
            try
            {
                if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                {
                    return true;
                }

                if (System.ComponentModel.LicenseManager.UsageMode ==
                    System.ComponentModel.LicenseUsageMode.Designtime)
                {
                    return true;
                }
            }
            catch
            {
                // При отсутствии контекста конструктора считаем, что это обычный запуск
            }

            return AppContext.BaseDirectory.Contains("WinFormsDesigner", StringComparison.OrdinalIgnoreCase);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // В конструкторе формы видео не загружаем
            if (IsInDesignMode() || Player.Source is not null)
            {
                return;
            }

            var videoPath = Path.Combine(AppContext.BaseDirectory, "Media", VideoFileName);
            if (!File.Exists(videoPath))
            {
                ShowError($"Видеофайл не найден:{Environment.NewLine}{videoPath}");
                return;
            }

            try
            {
                Player.IsMuted = true;
                Player.Source = new Uri(videoPath, UriKind.Absolute);

                // При LoadedBehavior="Manual" файл открывается и запускается только после Play()
                Player.Play();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось открыть видео." + Environment.NewLine + ex.Message);
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            _mediaReady = false;
            Player.Stop();
            Player.Close();
            Player.Source = null;
        }

        private void OnMediaOpened(object sender, RoutedEventArgs e)
        {
            _mediaReady = true;
            ErrorText.Visibility = Visibility.Collapsed;
        }

        private void OnMediaEnded(object sender, RoutedEventArgs e)
        {
            if (!_mediaReady)
            {
                return;
            }

            // Зацикливаем видео
            Player.Position = TimeSpan.Zero;
            Player.Play();
        }

        private void OnMediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            var details = e.ErrorException?.Message;
            ShowError("Не удалось воспроизвести видео." +
                      (string.IsNullOrWhiteSpace(details) ? string.Empty : Environment.NewLine + details));
        }

        private void ShowError(string message)
        {
            _mediaReady = false;
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
