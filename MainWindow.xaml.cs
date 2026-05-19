using NASACLI_13B;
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

namespace NasaWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
   
    public partial class MainWindow : Window
    {
        public List<Statisztika> adatok = new List<Statisztika>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MindenAdat_Click(object sender, RoutedEventArgs e)
        {
            Program.Beolvas();
            valami.ItemsSource = Program.kuldetesek;
        }

        private void valami_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(valami.SelectedItem is Kuldetes kuldetes) 
            {
                pbTeher.Value = kuldetes.HasznosTeher;
                lblName.Content = kuldetes.Nev;
            }


        }

        private void Statisztika_Click(object sender, RoutedEventArgs e)
        {
            var emberesKuldetes = Program.kuldetesek.Where(k => k.Legenyseg != 0).ToList();
            var nemEmberesKuldetes = Program.kuldetesek.Where(k => k.Legenyseg == 0).ToList();

            adatok.Clear();

            adatok.Add(new Statisztika("Emberes küldetések", emberesKuldetes.Count(),
                $"{emberesKuldetes.Average(k => k.HasznosTeher):f2} kg", $"{emberesKuldetes.Average(k => k.Koltseg):f2} mrd USD$"));

            adatok.Add(new Statisztika("Nem emberes küldetések", nemEmberesKuldetes.Count(),
                $"{nemEmberesKuldetes.Average(k => k.HasznosTeher):f2} kg", $"{nemEmberesKuldetes.Average(k => k.Koltseg):f2} mrd USD$"));

            valami.ItemsSource = adatok;
            lblName.Content = "statisztika";
        }
    }
}