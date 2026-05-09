using apprentissage.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace apprentissage.ViewModels
{
    internal class ProfileViewModel : BaseViewModel
    {
        private ObservableCollection<Revenu> _revenu = new ObservableCollection<Revenu>();
        public ObservableCollection<Revenu> Revenu
        { get => _revenu; set => SetProperty(ref _revenu, value); }

        private ObservableCollection<Depense> _depense = new ObservableCollection<Depense>();
        public ObservableCollection<Depense> Depense
        { get => _depense; set => SetProperty(ref _depense, value); }

        private string _nom;
        public string Nom
        { get => _nom; set => SetProperty(ref _nom, value); }

        private string _montant;
        public string Montant
        { get => _montant; set => SetProperty(ref _montant, value); }

        private string _type;
        public string Type
        { get => _type; set => SetProperty(ref _type, value); }

        private decimal _totalRevenus;
        public decimal TotalRevenus
        { get => _totalRevenus; set => SetProperty(ref _totalRevenus, value); }

        private decimal _totalDepenses;
        public decimal TotalDepenses
        { get => _totalDepenses; set => SetProperty(ref _totalDepenses, value); }

        private decimal _solde;
        public decimal Solde
        { get => _solde; set => SetProperty(ref _solde, value); }

        public ICommand AjouterRevenuCommand { get; }
        public ICommand AjouterDepenseCommand { get; }

        public ProfileViewModel()
        {
            AjouterRevenuCommand = new RelayCommand(() => AjouterRevenu());
            AjouterDepenseCommand = new RelayCommand(() => AjouterDepense());
        }

        public void AjouterRevenu()
        {
            if (!decimal.TryParse(Montant, out decimal montantParsed))
                return;

            Revenu.Add(new Revenu { Nom = Nom, Montant = montantParsed, Type = Type });
            Refresh();
        }

        public void AjouterDepense()
        {
            if (!decimal.TryParse(Montant, out decimal montantParsed))
                return;

            Depense.Add(new Depense { Nom = Nom, Montant = montantParsed, Type = Type });
            Refresh();
        }

        public void Refresh()
        {
            TotalRevenus = Revenu.Sum(r => r.Montant);
            TotalDepenses = Depense.Sum(d => d.Montant);
            Solde = TotalRevenus - TotalDepenses;
        }
    }
}