using katalogOkienkowy;
using System.Security.Cryptography.X509Certificates;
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

namespace katalogOkienkowy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Product> produkty;
        public MainWindow()
        {
            InitializeComponent();

            //stwórz listę kilku produktów - części komputerowych
            //zamiast List<Produkt> produkty = new List<Produkt>
            //używamy pola klasy MainWindow, żeby można było z tej listy korzystać w
            //innych metodach klasy MainWindow
            produkty = new List<Product>
            {
                new Product("Procesor Intel Core i9", 1500.00, "Procesory", 10, 1),
                new Product("Karta graficzna NVIDIA GeForce RTX 3080", 4000.00, "Karty graficzne", 5, 1),
                new Product("Płyta główna ASUS ROG Strix Z590-E", 1200.00, "Płyty główne", 8, 1),
                new Product("Pamięć RAM Corsair Vengeance LPX 16GB", 400.00, "Pamięci RAM", 20, 1),
                new Product("Dysk SSD Samsung 970 EVO Plus 1TB", 600.00, "Dyski SSD", 15, 1)
            };

            //EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            //EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
            //przeniesione do AktualizujStatystyki() żeby można było z niej korzystać w
            //innych metodach klasy MainWindow
            AktualizujStatystyki();
            ButtonDodaj.IsEnabled = false;
        }
        private void AktualizujStatystyki()
        {
            EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            EtykietaWartoscMagazynu.Text = $"{Product.ObliczWartoscMagazynu(produkty):f2} zł";
        }
        private void ZamknijOkno(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            //ZAD1. jeżeli nie ma czego usuwac to wyświetl komunikat w postaci okna modalnego
            // z messageboximage.information i return z metody
            if (produkty.Count > 0)
            {
                //ZAD2. wyswietl nazwe produktu w oknie modalnym z zapytaniem czy na pewno usunąć produkt
                produkty.RemoveAt(produkty.Count - 1); // Usuwa ostatni produkt z listy
                AktualizujStatystyki(); // Aktualizuje statystyki po usunięciu produktu
            }
            //ZAD3. przy pustej liście wyłącz przycisk "Usuń produkt" (przycisk UsunProdukt) -
            //w tym celu ustaw właściwość IsEnabled na false
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // to tylko wyświetli okienko ale nie zrobi nic z informacją zwrotną
            //MessageBox.Show("Zamknąć katalog?", "Zamykanie", MessageBoxButton.YesNo, MessageBoxImage.Question);
            //to samo ale odbieramy wynik
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?",
                                                    "Zamykanie",
                                                    MessageBoxButton.YesNo,
                                                    MessageBoxImage.Question);
            //jeśli kliknięto "Nie" to anulujemy zamykanie okna
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true; //zdarzenie zamykania okna zostaje anulowane
            }
        }
        
        private void ZmianaDostepnosci(object sender, RoutedEventArgs e)
        {
            if(CheckBoxDostepnoscProduktow.IsChecked == true)
            {
                CheckBoxDostepnoscProduktow.Content = "Produkt dostępny";
            }
            else
            {
                CheckBoxDostepnoscProduktow.Content = "Produkt nidostępny";
            }
        }

        private void zmianaKategorii(object sender, SelectionChangedEventArgs e)
        {
            //ponieważ combobox zawiera obiekty typu ComboBoxItem,
            //a nie stringi, to trzeba pobrać właściwość Content z wybranego elementu
            //jeżeli w combobox nic nie wybrano to SelectedItem będzie null, więc trzeba to sprawdzić
            if (ComboBoxKategoriaProduktu.SelectedItem is ComboBoxItem wybranaPozycja)
            {
                string wybranaKategoria = wybranaPozycja.Content.ToString() ?? "Bez kategorii";
                EtykietaPodglad.Text = $"Wybrano kategorię: {wybranaKategoria}";
            }
        }

        private void ComboBoxKategoriaProduktu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //ponieważ combobox zawiera obiekty typu ComboBoxItem,
            //a nie stringi, to trzeba pobrać właściwość Content z wybranego elementu
            //jeżeli w combobox nic nie wybrano to SelectedItem będzie null, więc trzeba to sprawdzić
            if (ComboBoxKategoriaProduktu.SelectedItem is ComboBoxItem wybranaPozycja)
            {
                string wybranaKategoria = wybranaPozycja.Content.ToString() ?? "Bez kategorii";
                EtykietaPodglad.Text = $"Wybrano kategorię: {wybranaKategoria}";
            }
        }

        private void TextBoxNazwaProduktu_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox pole = (TextBox)sender;
            if (pole == TextBoxNazwaProduktu)
            {
                bool poprawneDane = !string.IsNullOrWhiteSpace(pole.Text);
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
            }
            if (pole == TextBoxCenaProduktu || pole == TextBoxIloscProduktu)
            {
                bool poprawneDane = true;
                if (pole.Text == "") poprawneDane = false;
                {
                    poprawneDane = false;
                }
                if (!double.TryParse(pole.Text, out double wynik))
                {
                    if (wynik < 0) poprawneDane = false;
                }
                else
                {
                    poprawneDane = false;
                }
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
                if (TextBoxCenaProduktu.Background == Brushes.White &&
                    TextBoxIloscProduktu.Background == Brushes.White &&
                    TextBoxNazwaProduktu.Background == Brushes.White)
                {
                    ButtonDodaj.IsEnabled = true;
                }
                else
                {
                    ButtonDodaj.IsEnabled = false;
                }
            }
        }
                public void GegrujPodglad()
                {
                    string podgladProduktu = string.Empty;
                    podgladProduktu += $"Nazwa: {TextBoxNazwaProduktu.Text}, \n";
                    podgladProduktu += $"Cena: {TextBoxCenaProduktu.Text}, \n";
                    podgladProduktu += $"Ilość: {TextBoxIloscProduktu.Text}, \n";
                    podgladProduktu += $"Kategoria: {(ComboBoxKategoriaProduktu.SelectedItem as ComboBoxItem)?.Content},\n";
                    podgladProduktu += $"Dostępność: {(CheckBoxDostepnoscProduktu.IsChecked == true ? "Dostępny" : "Niedostępny")}";
                    EtykietaPodglad.Text = podgladProduktu;
        }
            }
        }