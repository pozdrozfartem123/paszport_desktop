using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace AplikacjaDesktopowa2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly string[] KnownExtensions = { ".jpg", ".jpeg", ".png" };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtNumer_LostFocus(object sender, RoutedEventArgs e)
        {
            UpdateImagesByNumber(txtNumer.Text);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var imie = txtImie.Text?.Trim();
            var nazwisko = txtNazwisko.Text?.Trim();

            if (string.IsNullOrEmpty(imie) || string.IsNullOrEmpty(nazwisko))
            {
                MessageBox.Show("Wdech... Wprowadź dane", "Brak danych", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var kolor = GetSelectedEyeColor();
            MessageBox.Show($"{imie} {nazwisko} kolor oczu {kolor}", "Dane", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private string GetSelectedEyeColor()
        {
            if (rbNiebieskie.IsChecked == true) return "Niebieskie";
            if (rbZielone.IsChecked == true) return "Zielone";
            if (rbPiwne.IsChecked == true) return "Piwne";
            return "nieznany";
        }

        private void UpdateImagesByNumber(string? number)
        {
            number = number?.Trim();
            if (string.IsNullOrEmpty(number))
            {
                
                return;
            }

            var baseNameZdjecie = $"{number}-zdjecie";
            var baseNameOdcisk = $"{number}-odcisk";

            var pathZdjecie = FindOnDiskWithExtensions(baseNameZdjecie);
            var pathOdcisk = FindOnDiskWithExtensions(baseNameOdcisk);

            if (pathZdjecie != null)
                SetImageFromFile(obraz1, pathZdjecie);
            else if (!TrySetImageFromPack(obraz1, baseNameZdjecie))
                obraz1.Source = null;

            if (pathOdcisk != null)
                SetImageFromFile(obraz2, pathOdcisk);
            else if (!TrySetImageFromPack(obraz2, baseNameOdcisk))
                obraz2.Source = null;
        }

        private static string? FindOnDiskWithExtensions(string baseName)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var candidateDirs = new[]
            {
                Path.Combine(baseDir, "zdj"),
                Path.Combine(baseDir, "Images"),
                baseDir
            };

            foreach (var dir in candidateDirs)
            {
                foreach (var ext in KnownExtensions)
                {
                    try
                    {
                        var p = Path.Combine(dir, baseName + ext);
                        if (File.Exists(p)) return p;
                    }
                    catch
                    {
                        
                    }
                }
            }

            return null;
        }

        private static void SetImageFromFile(Image img, string filePath)
        {
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(filePath, UriKind.Absolute);
                bmp.EndInit();
                bmp.Freeze();
                img.Source = bmp;
            }
            catch
            {
                img.Source = null;
            }
        }

        private static bool TrySetImageFromPack(Image img, string baseName)
        {
          
            var packCandidates = new[]
            {
                $"pack://application:,,,/zdj/{baseName}.jpg",
                $"pack://application:,,,/zdj/{baseName}.png",
                $"pack://application:,,,/Images/{baseName}.jpg",
                $"pack://application:,,,/Images/{baseName}.png",
                $"pack://application:,,,/{baseName}.jpg",
                $"pack://application:,,,/{baseName}.png"
            };

            foreach (var uriStr in packCandidates)
            {
                try
                {
                    var uri = new Uri(uriStr, UriKind.Absolute);
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = uri;
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    bmp.Freeze();
                    img.Source = bmp;
                    return true;
                }
                catch
                {
                    
                }
            }

            return false;
        }
    }
}