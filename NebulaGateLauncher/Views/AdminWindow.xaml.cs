using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;

namespace NebulaGateLauncher.Views
{
    public partial class AdminWindow : Window
    {
        private string serverFolder = "Server";

        public AdminWindow()
        {
            InitializeComponent();
            LoadNews();
        }

        private void LoadNews()
        {
            string path = Path.Combine("Data", "news.txt");
            if (File.Exists(path))
                NewsEditor.Text = File.ReadAllText(path);
        }

        private void SaveNews_Click(object sender, RoutedEventArgs e)
        {
            Directory.CreateDirectory("Data");
            File.WriteAllText(Path.Combine("Data", "news.txt"), NewsEditor.Text);
            MessageBox.Show("Новости сохранены.");
        }

        private void ChangeCover_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Images|*.jpg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                Directory.CreateDirectory("Data");
                File.Copy(dialog.FileName, Path.Combine("Data", "cover.jpg"), true);
                MessageBox.Show("Обложка обновлена.");
            }
        }

        private void UploadVersion_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Game exe|*.exe";

            if (dialog.ShowDialog() != true)
                return;

            string selectedExe = dialog.FileName;
            string gameFolder = Path.GetDirectoryName(selectedExe);

            if (Directory.Exists(serverFolder))
                Directory.Delete(serverFolder, true);

            CopyDirectory(gameFolder, serverFolder);

            string version = DateTime.Now.ToString("yyyyMMddHHmmss");
            File.WriteAllText(Path.Combine(serverFolder, "version.txt"), version);

            MessageBox.Show("Новая версия загружена.");
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string name = Path.GetFileName(file);
                string dest = Path.Combine(destDir, name);
                File.Copy(file, dest, true);
            }

            foreach (string folder in Directory.GetDirectories(sourceDir))
            {
                string name = Path.GetFileName(folder);
                string dest = Path.Combine(destDir, name);
                CopyDirectory(folder, dest);
            }
        }
    }
}
