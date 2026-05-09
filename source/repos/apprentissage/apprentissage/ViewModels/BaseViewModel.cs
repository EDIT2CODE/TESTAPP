using System.ComponentModel;
using System.Runtime.CompilerServices;

// Tous tes ViewModels héritent de cette classe
// Elle gère tout le mécanisme INotifyPropertyChanged à ta place
public class BaseViewModel : INotifyPropertyChanged
{
    // L'alarme que la View écoute automatiquement via le Binding
    public event PropertyChangedEventHandler PropertyChanged;

    // Tu appelles cette méthode dans chaque setter pour prévenir la View
    // [CallerMemberName] détecte automatiquement le nom de la propriété appelante
    // → tu n'as jamais besoin d'écrire OnPropertyChanged("Prenom"), juste OnPropertyChanged()
    protected void OnPropertyChanged([CallerMemberName] string name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // Version alternative : met à jour la variable ET prévient la View en une ligne
    // Utilisation : SetProperty(ref _prenom, value)
    // Au lieu de : _prenom = value; OnPropertyChanged();
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string name = null)
    {
        // Si la valeur n'a pas changé, inutile de prévenir la View
        if (Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true; // retourne true si la valeur a vraiment changé
    }
}