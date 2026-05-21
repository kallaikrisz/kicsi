using ablak.AdatKotes;

namespace ablak.ViewModels
{
    // Az 'ObservableObject' öröklésével ez az osztály is tud már "kiabálni" a WPF-nek
    public class MainViewModel : ObservableObject
    {
        private object _currentView;

        // Ez a tulajdonság tárolja az éppen aktuális nézetet (lehet Kezdőlap, Beállítások, stb.)
        public object CurrentView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                // Itt használjuk a korábban megírt "vészharangot"
                // Mivel nem írunk a zárójelbe semmit, a [CallerMemberName] 
                // automatikusan behelyettesíti, hogy "CurrentView"
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            // Ide jön majd az indítási logika: melyik nézettel induljon a program
        }
    }
}