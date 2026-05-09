// LoginViewModel.cs
using System.Windows.Input;

public class LoginViewModel : BaseViewModel
{
    public event Action LoginReussi;

    private string _motDePasse;
    public string MotDePasse
    {
        get => _motDePasse;
        set => SetProperty(ref _motDePasse, value);
    }

    private string _identifiant;
    public string Identifiant
    {
        get => _identifiant;
        set => SetProperty(ref _identifiant, value);
    }

    private string _erreur;
    public string Erreur
    {
        get => _erreur;
        set => SetProperty(ref _erreur, value);
    }

    public ICommand ConnexionCommand { get; }

    public LoginViewModel()
    {
        ConnexionCommand = new RelayCommand(
            execute: () => Connexion(),
            canExecute: () => !string.IsNullOrEmpty(Identifiant)
                           && !string.IsNullOrEmpty(MotDePasse)
        );
    }

    private void Connexion()
    {
        // Tu vérifies en BDD ici via un Service
        if (Identifiant == "admin" && MotDePasse == "1234")
        {
            LoginReussi?.Invoke(); // déclenche l'événement → App.xaml.cs réagit
        }
        else
        {
            Erreur = "Identifiant ou mot de passe incorrect";
        }
    }
}