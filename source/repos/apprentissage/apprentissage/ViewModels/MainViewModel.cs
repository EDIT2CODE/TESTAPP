using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace apprentissage.ViewModels
{
    // MainViewModel.cs : gère la navigation
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _pageActuelle;
        public BaseViewModel PageActuelle
        {
            get => _pageActuelle;
            set => SetProperty(ref _pageActuelle, value);
        }

        public ICommand AllerAccueilCommand { get; }
        public ICommand AllerInfoCommand { get; }
        public ICommand AllerProfileCommand { get; }

        public MainViewModel()
        {
            // Page affichée au démarrage
            _pageActuelle = new AccueilViewModel();

            AllerAccueilCommand = new RelayCommand(() => PageActuelle = new AccueilViewModel());
            AllerInfoCommand = new RelayCommand(() => PageActuelle = new InfoViewModel());
            AllerProfileCommand = new RelayCommand(() => PageActuelle = new ProfileViewModel());
        }
    }
}
