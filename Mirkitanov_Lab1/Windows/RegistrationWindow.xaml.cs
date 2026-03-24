using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Mirkitanov_Lab1.Servises;

namespace Mirkitanov_Lab1.Windows
{
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string role = ((ComboBoxItem)cmbRole.SelectedItem).Content.ToString();
            bool success = AuthService.Register(
                txtLogin.Text,
                txtPassword.Password,
                role,
                txtFullName.Text
            );

            if (success)
            {
                MessageBox.Show("Регистрация успешна");
                this.Close(); // закрываем окно регистрации
            }
            else
            {
                MessageBox.Show("Ошибка регистрации (возможно логин уже существует)");
            }
        }
    }
}