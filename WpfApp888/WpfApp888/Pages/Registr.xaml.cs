using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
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

using Path = System.IO.Path;

namespace WpfApp888.Pages
{
    /// <summary>
    /// Логика взаимодействия для Registr.xaml
    /// </summary>
    public partial class Registr :Page
    {
     
        public Registr ()
        {
            InitializeComponent( );
            DataContext = ((MainWindow)Application.Current.MainWindow).CurrentDoctor;

        }
        private void RegisterDoctor_Click(object sender, RoutedEventArgs e)
        {
          
            var doctor = new Doctor();
            doctor.LastName = LastNameBox.Text;
            doctor.Name = NameBox.Text;
            doctor.MiddleName = MiddleNameBox.Text;
            doctor.Password = PasswordBox.Text;
            doctor.Specialisation = SpecialisationBox.Text;

            
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            doctor.Id = mainWindow.GenerateId(5);

          
            string doctorsPath = "Doctors";
            Directory.CreateDirectory(doctorsPath);

            string filePath = Path.Combine(doctorsPath, $"D_{doctor.Id}.json");

            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            string json = JsonSerializer.Serialize(doctor, jsonOptions);
            File.WriteAllText(filePath, json);

        
            mainWindow.CurrentDoctor = doctor;

            MessageBox.Show($"Доктор зарегистрирован! ID: {doctor.Id}");

        
            NavigationService.Navigate(new DoctorsPage());
        }

        private void RegisterBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
   

    }
}
