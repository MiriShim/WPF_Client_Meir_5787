using DTO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class wListOfStudents : Window
    {
        public wListOfStudents()
        {
            InitializeComponent();
        }

        private   void Window_Loaded1(object sender, RoutedEventArgs e)
        {
            HttpClient client = new HttpClient();

            try
            {
                List<StudentDTO> students =
                      client.GetFromJsonAsync<List<StudentDTO>>(
                        "https://localhost:44300/api/students").Result !;

                dgStudents.ItemsSource = students;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        // האירוע מופעל אוטומטית ברגע שהחלון נטען ומוצג על המסך
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // יצירת אובייקט שמאפשר לנו לשלוח בקשות לשרת דרך האינטרנט
            HttpClient client = new HttpClient();

            try // ננסה לבצע את הפעולות; אם תהיה שגיאה, נעבור ל-catch
            {
                // שליחת בקשת GET לכתובת ה-API של השרת.
                // התשובה מגיעה בפורמט JSON והיא מומרת אוטומטית לרשימה של Student.
                // .Result - ממתין עד שהתשובה חוזרת מהשרת
                // ! - אומר לקומפיילר: "אני יודע שהתוצאה לא תהיה null"
                List<StudentDTO> students =
                      client.GetFromJsonAsync<List<StudentDTO>>(
                        "https://localhost:44300/api/students").Result!;

                // חיבור הרשימה לטבלה (DataGrid) שעל המסך,
                // כך שכל תלמיד יוצג בשורה נפרדת
                dgStudents.ItemsSource = students;
            }
            catch (Exception ex)
            {
                // אם משהו השתבש (למשל השרת לא פעיל), נציג הודעה עם תיאור השגיאה
                MessageBox.Show(ex.Message);
            }
        }
    }
}