using ablak.AdatKotes;
using ablak.Models; // Beimportáljuk a Model mappát

namespace ablak.ViewModels
{
    public class HomeViewModel : ObservableObject
    {
        // Létrehozunk egy tulajdonságot a felület számára
        public Felhasznalo AktualisDiak { get; set; }

        public HomeViewModel()
        {
            // Példányosítjuk a diákot konkrét adatokkal
            AktualisDiak = new Felhasznalo
            {
                Nev = "Kovács Péter",
                Szerep = "11.B osztályos tanuló"
            };
        }
    }
}