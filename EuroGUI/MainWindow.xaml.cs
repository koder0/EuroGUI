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
using MySql.Data.MySqlClient;

namespace EuroGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string connectionString = "datasource=127.0.0.1;port=3306;username=root;password=;database=eurovizio;";
        private readonly MySqlConnection connection;
        List<Eloadok> eloadok = new List<Eloadok>();
        public MainWindow()
        {
            InitializeComponent();
            connection = new MySqlConnection(connectionString);
            connection.Open();
            string query = "SELECT ev, eloado, cim, helyezes, pontszam FROM dal";
            MySqlCommand command = new MySqlCommand(query, connection); 
            MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                int ev = reader.GetInt32("ev");
                string eloado = reader.GetString("eloado");
                string cim = reader.GetString("cim");
                int helyezes = reader.GetInt32("helyezes");
                int pontszam = reader.GetInt32("pontszam");
                Eloadok eloadok1 = new Eloadok(ev, eloado, cim, helyezes, pontszam);
                eloadok.Add(eloadok1);
            }
            //connection.Close()
            eredmenyTabla.ItemsSource = eloadok;
            reader.Close();


        }

        private void Feladat4Button_Click(object sender, RoutedEventArgs e)
        {
            Eloadok kivalasztott = eredmenyTabla.SelectedItem as Eloadok;
            string lekerdezes = $"SELECT datum FROM dal INNER JOIN verseny ON dal.ev=verseny.ev WHERE dal.cim = '{kivalasztott.Cim}'";
            MySqlCommand command = new MySqlCommand(lekerdezes, connection);
                MySqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    string datum = reader.GetDateTime("datum").ToString();
                    feladat4Label.Content = $"Dátuma: {datum}";
                }
                reader.Close();
        }

        private void Feladat5Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Feladat6Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Feladat7Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}