using ablak.AdatKotes;
using ablak.Models; // Beimportáljuk a Model mappát

namespace ablak.ViewModels
{
    public class SettingsViewModel : ObservableObject
    {
        // Létrehozunk egy tulajdonságot a felület számára
        public Felhasznalo Rendszergazda { get; set; }

        public SettingsViewModel()
        {
            // Példányosítjuk a tanárt konkrét adatokkal
            Rendszergazda = new Felhasznalo
            {
                Nev = "Nagy Géza",
                Szerep = "Informatika Tanár / Rendszergazda"
            };
        }
    }
}