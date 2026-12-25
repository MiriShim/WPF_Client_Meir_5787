using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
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
using static System.Net.WebRequestMethods;

namespace WPF_Client
{
    /// <summary>
    /// Interaction logic for wAddStudent.xaml
    /// </summary>
    public partial class wAddStudent : Window
    {

        public wAddStudent()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(CodeBox.Text, out int code) ||
                !int.TryParse(HouseBox.Text, out int house))
            {
                ErrorText.Text = "יש להזין מספר בשדות 'קוד' ו'מספר בית'.";
                return;
            }

            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordInput.Password))
            {
                ErrorText.Text = "יש למלא שם, דוא\"ל וסיסמה.";
                return;
            }
            StudentDTO newStudent = new StudentDTO()
            {
                Code = code,
                Name = NameBox.Text.Trim(),
                Email = EmailBox.Text.Trim(),
                Password = PasswordInput.Password,
                Address_City = CityBox.Text.Trim(),
                Address_Street = StreetBox.Text.Trim(),
                Address_HouseNumber = house
            };

            string route = "https://localhost:44300/api/Student";

            HttpClient clientDriver = new HttpClient();

            var response = clientDriver.PostAsJsonAsync<StudentDTO>(route, newStudent);

            if (response.IsCompletedSuccessfully)
                MessageBox.Show("פרטי התלמיד נקלטו.");
            else
                MessageBox.Show("פרטי התלמיד לא נקלטו.");
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

        private void viewList(object sender, RoutedEventArgs e)
        {
            (new wlist
        }
    }
}
