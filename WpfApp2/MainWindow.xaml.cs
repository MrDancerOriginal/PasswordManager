using PasswordGenerator;
using System.IO;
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

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonPass_Click(object sender, RoutedEventArgs e)
        {
            //Генерація паролю
            var pwd = new Password();
            var password = pwd.Next();

            //Вставив в поле вводу
            Pass.Text = password;
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {

            var password = Pass.Text;
            var email = Em_Us.Text;
            var website = Web.Text;

            var path = "C:\\Users\\Denys\\source\\repos\\WpfApp2\\WpfApp2\\Saves\\";
            var fileName = "password.txt";

            var data = $"Website: [{website}], Email: [{email}], Password [{password}]\n";

            File.AppendAllText(path + fileName, data);

        }
    }
}