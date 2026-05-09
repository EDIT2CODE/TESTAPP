using System;
using System.Windows.Input;

// Permet à un bouton XAML d'appeler une méthode du ViewModel
// Sans ça, un bouton ne peut pas parler au ViewModel directement
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool> _canExecute;

    // execute    → la méthode à appeler quand on clique
    // canExecute → (optionnel) condition pour activer/désactiver le bouton
    public RelayCommand(Action execute, Func<bool> canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    // WPF appelle ça pour savoir si le bouton doit être cliquable ou grisé
    public bool CanExecute(object parameter)
        => _canExecute == null || _canExecute();

    // WPF appelle ça quand l'utilisateur clique
    public void Execute(object parameter)
        => _execute();

    // Permet de forcer WPF à re-vérifier si le bouton est cliquable
    public event EventHandler CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}