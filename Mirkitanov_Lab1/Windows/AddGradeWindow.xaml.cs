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
    public partial class AddGradeWindow : Window
    {
        public AddGradeWindow()
        {

            InitializeComponent();
            dpLessonDate.SelectedDate = DateTime.Now;

            // Загружаем студентов
            cmbStudent.ItemsSource = GradeService.GetAllStudents().DefaultView;

            // Загружаем дисциплины текущего учителя
            if (AuthService.CurrentUser.Role == Models.UserRole.Teacher)
            {
                cmbDiscipline.ItemsSource = GradeService.GetDisciplinesForTeacher(AuthService.CurrentUser.Id).DefaultView;
            }
            else if (AuthService.CurrentUser.Role == Models.UserRole.Admin)
            {
                cmbDiscipline.ItemsSource = GradeService.GetAllDisciplines().DefaultView;
            }
        }



        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка заполнения
                if (cmbStudent.SelectedValue == null ||
                    cmbDiscipline.SelectedValue == null ||
                    string.IsNullOrWhiteSpace(txtValue.Text))
                {
                    MessageBox.Show("Заполните все поля");
                    return;
                }

                int studentId = (int)cmbStudent.SelectedValue;
                int disciplineId = (int)cmbDiscipline.SelectedValue;
                string gradeType = ((ComboBoxItem)cmbGradeType.SelectedItem).Content.ToString();
                int value = int.Parse(txtValue.Text);
                DateTime lessonDate = dpLessonDate.SelectedDate ?? DateTime.Now;

                GradeService.AddGrade(studentId, disciplineId, gradeType, value, lessonDate);

                MessageBox.Show("Оценка добавлена");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
