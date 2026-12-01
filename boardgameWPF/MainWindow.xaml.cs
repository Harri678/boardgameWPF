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

namespace boardgameWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                dgBoardGames.ItemsSource = Database.GetBoardgames();
                cbCategory.ItemsSource = Database.GetCategories();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Adatbazis hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(tbName.Text) || cbCategory.SelectedIndex == null || string.IsNullOrWhiteSpace(tbPlayers.Text))
            {
                MessageBox.Show("Tolts ki minden mezot");
                return;
            }

            if(!int.TryParse(tbPlayers.Text, out int players) || players < 1)
            {
                MessageBox.Show("A jatekosok szama pozitiv egesz szam legyen");
                return;
            }

            Database.AddBoardGame(tbName.Text, cbCategory.Text, players);

            dgBoardGames.ItemsSource = Database.GetBoardgames();

            tbName.Clear();
            cbCategory.SelectedIndex = -1;
            tbPlayers.Clear();

            MessageBox.Show("SIkeresen felveve"); return;
        }
    }
}