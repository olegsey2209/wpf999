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
    /// Логика взаимодействия для Priem.xaml
    /// </summary>
    public partial class Priem : Page
    {


        public Priem()
        {
            InitializeComponent();
            DataContext = Application.Current.MainWindow;
        }
        private void AddPriem_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (mainWindow.SelectedPacient == null)
            {
                MessageBox.Show("Выберите пациента!");
                return;
            }

            var newAppointment = new AppointmentStory
            {
                Date = DateTime.Now.ToString("dd.MM.yyyy"),
                DoctorId = mainWindow.CurrentDoctor.Id,
                Diagnosis = ((TextBox)FindName("AppointmentDiagnosis"))?.Text ?? "",
                Recomendations = ((TextBox)FindName("AppointmentRecomendations"))?.Text ?? ""
            };

            mainWindow.SelectedPacient.AppointmentStories.Add(newAppointment);
            mainWindow.SavePacient(mainWindow.SelectedPacient);

            MessageBox.Show("Прием добавлен!");
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
