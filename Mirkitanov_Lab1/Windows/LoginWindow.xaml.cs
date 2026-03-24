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
using Mirkitanov_Lab1;
using Mirkitanov_Lab1.Servises;

namespace Mirkitanov_Lab1.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (AuthService.Login(txtLogin.Text, txtPassword.Password))
            {
                MainWindow main = new MainWindow();
                main.Show();
                this.Close(); // закрываем окно входа после успешного входа
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Скрываем текущее окно входа
            this.Hide();

            RegistrationWindow reg = new RegistrationWindow();
            // Подписываемся на закрытие окна регистрации
            reg.Closed += (s, args) =>
            {
                // После закрытия регистрации показываем окно входа снова
                this.Show();
            };
            reg.ShowDialog(); // можно Show, но ShowDialog проще для модальности
        }
    }
}
