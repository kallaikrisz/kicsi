using ablak.ViewModels;
using System.Windows;

namespace ablak
{
    public partial class MainWindow : Window
    {
        // Létrehozzuk a központi vezérlőnket (az Agyat)
        MainViewModel _mainVM = new MainViewModel();

        public MainWindow()
        {
            InitializeComponent();

            // Ez a sor köti össze a vizuális ablakot a logikai vezérlővel
            this.DataContext = _mainVM;

            // Kezdő nézet beállítása
            _mainVM.CurrentView = new HomeViewModel();
        }

        // A Kezdőlap gomb eseménykezelője
        private void Home_Click(object sender, RoutedEventArgs e)
        {
            _mainVM.CurrentView = new HomeViewModel();
        }

        // A Beállítások gomb eseménykezelője
        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            _mainVM.CurrentView = new SettingsViewModel();
        }
    }
}