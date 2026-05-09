using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace apprentissage
{
    public partial class LoginWindow : Window  // manque partial et : Window
    {
        public LoginWindow()
        {
            InitializeComponent(); // manque le constructeur
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.MotDePasse = PasswordBox.Password;
        }
    }
}
