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

namespace WpfApp888.Pages
{
    /// <summary>
    /// Логика взаимодействия для IzmPac.xaml
    /// </summary>
    public partial class IzmPac : Page
    {
       
        public IzmPac()
        {
            InitializeComponent();
            DataContext = Application.Current.MainWindow;
        }
        private void SearchPatient_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (!int.TryParse(SearchPatientId.Text, out int patientId))
            {
                MessageBox.Show("Введите корректный ID пациента!");
                return;
            }

            var pacient = mainWindow.Pacients.FirstOrDefault(p => p.Id == patientId);
            if (pacient == null)
            {
                MessageBox.Show("Пациент не найден!");
                return;
            }

            mainWindow.SelectedPacient = pacient;

            DataContext = null;
            DataContext = Application.Current.MainWindow;

            MessageBox.Show($"Пациент {pacient.LastName} {pacient.Name} найден!");
        }

        private void SaveIzm_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (mainWindow.SelectedPacient == null)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            if (string.IsNullOrWhiteSpace(mainWindow.SelectedPacient.LastName) ||
                string.IsNullOrWhiteSpace(mainWindow.SelectedPacient.Name) ||
                string.IsNullOrWhiteSpace(mainWindow.SelectedPacient.Birthday))
            {
                MessageBox.Show("Заполните обязательные поля (Фамилия, Имя, Дата рождения)!");
                return;
            }

            mainWindow.SavePacient(mainWindow.SelectedPacient);
            MessageBox.Show("Изменения сохранены!");
        }

        private void DeletePatient_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (mainWindow.SelectedPacient == null)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить пациента {mainWindow.SelectedPacient.LastName} {mainWindow.SelectedPacient.Name}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                mainWindow.DeletePacient(mainWindow.SelectedPacient);
                mainWindow.SelectedPacient = null;


                DataContext = null;
                DataContext = Application.Current.MainWindow;

                MessageBox.Show("Пациент удален!");
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void SearchPatientId_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

    }
}
