using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ablak.AdatKotes
{
    /* Ez az osztály a "hírvivő". 
       Bármelyik osztály, amelyik ebből származik, képes lesz szólni 
       a WPF felületnek, hogy: "Hahó, megváltozott egy adatom!"
    */
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            // Ez a sor küldi el az értesítést a felületnek
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}