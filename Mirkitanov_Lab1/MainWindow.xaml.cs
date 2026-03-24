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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Mirkitanov_Lab1.Models;
using Mirkitanov_Lab1.Servises;
using Mirkitanov_Lab1.Windows;

namespace Mirkitanov_Lab1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            txtUserInfo.Text =
                $"Пользователь: {AuthService.CurrentUser.FullName} ({AuthService.CurrentUser.Role})";

            if (AuthService.CurrentUser.Role == UserRole.Student)
                btnAddGrade.IsEnabled = false;

            LoadGrades();
        }

        private void LoadGrades()
        {
            if (AuthService.CurrentUser.Role == UserRole.Admin)
            {
                dataGridGrades.ItemsSource = GradeService.GetAllGrades().DefaultView;
            }
            else if (AuthService.CurrentUser.Role == UserRole.Teacher)
            {
                //dataGridGrades.ItemsSource = GradeService.GetGrades(AuthService.CurrentUser.Id).DefaultView;
            }
            else
            {
                dataGridGrades.ItemsSource = GradeService.GetGrades(AuthService.CurrentUser.Id).DefaultView;
            }

        }

        // Автоматическое обновление при активации окна (например, после возврата из другого окна)
        private void Window_Activated(object sender, System.EventArgs e)
        {
            LoadGrades();
        }

        private void BtnAddGrade_Click(object sender, RoutedEventArgs e)
        {
            AddGradeWindow win = new AddGradeWindow();
            win.ShowDialog(); // после закрытия окна добавления оценка уже добавилась в БД, но DataGrid обновится при активации
            // Можно явно обновить сразу:
            LoadGrades();

            if (AuthService.CurrentUser.Role == UserRole.Student)
                btnAddGrade.IsEnabled = false;
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            // Создаём и показываем новое окно входа
            LoginWindow login = new LoginWindow();
            login.Show();

            // Теперь закрываем текущее окно
            this.Close();
        }

        private void dataGridGrades_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}