using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using NebulaGateLauncher.Services;

namespace NebulaGateLauncher.Views
{
    public partial class UserWindow : Window
    {
        public UserWindow()
        {
            InitializeComponent();
            LoadCover();
            LoadNews();
            UpdateVersionText();
        }

        private void Log(string text)
        {
            Dispatcher.Invoke(() =>
            {
                LogBox.AppendText($"{DateTime.Now:HH:mm:ss} — {text}{Environment.NewLine}");
                LogBox.ScrollToEnd();
            });
        }

        private void SetStatus(string text)
        {
            Dispatcher.Invoke(() => StatusText.Text = text);
        }

        private void UpdateVersionText()
        {
            var vPath = Path.Combine("Game", "version.txt");
            var version = File.Exists(vPath) ? File.ReadAllText(vPath).Trim() : "нет";
            VersionText.Text = $"Версия: {version}";
        }

        private void LoadCover()
        {
            var cover = Path.Combine("Data", "cover.jpg");
            if (File.Exists(cover))
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(Path.GetFullPath(cover));
                bmp.EndInit();
                CoverImage.Source = bmp;
            }
            else
            {
                // можно заложить цвет/заглушку
                CoverImage.Source = null;
            }
        }

        private void LoadNews()
        {
            var newsPath = Path.Combine("Data", "news.txt");
            if (File.Exists(newsPath))
            {
                NewsBox.Text = File.ReadAllText(newsPath);
            }
            else
            {
                NewsBox.Text = "Новостей нет.";
            }
        }

        private void Play_Click(object sender, RoutedEventArgs e)
        {
            var exe = Path.Combine("Game", "game.exe");
            if (!File.Exists(exe))
            {
                MessageBox.Show("Игра не установлена. Проверьте обновления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = Path.GetFullPath(exe),
                    UseShellExecute = true,
                    WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(exe))
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось запустить игру: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CheckUpdate_Click(object sender, RoutedEventArgs e)
        {
            Log("Проверка обновлений...");
            StatusText.Text = "Проверка...";

            bool updated = UpdateService.CheckAndUpdate(Log);

            if (updated)
            {
                StatusText.Text = "Обновление установлено.";
                UpdateVersionText();
            }
            else
            {
                StatusText.Text = "Обновлений нет.";
            }
        }
    }
}
