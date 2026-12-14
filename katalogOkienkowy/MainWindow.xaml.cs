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
            if (CheckBoxDostepnoscProduktow.IsChecked == true)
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
                EtykietaKomunikat.Text = $"Wybrano kategorię: {wybranaKategoria}";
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
                EtykietaKomunikat.Text = $"Wybrano kategorię: {wybranaKategoria}";
            }
        }

        private void ZmianaTekstu(object sender, TextChangedEventArgs e)
        {
            //najpierw identyfikujemy ktore z trzech pól wysłało zdarzenie TextChanged
            TextBox pole = (TextBox)sender;

            if (pole == TextBoxNazwaProduktu)
            {
                //sprawdzamy czy pole nie jest puste
                bool poprawneDane = !string.IsNullOrWhiteSpace(pole.Text);
                //zmień kolor pola w zależności od poprawności danych
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;

            }

            if (pole == TextBoxCenaProduktu || pole == TextBoxIloscProduktu)
            {
                //sprawdzamy poprawność liczbową wprowadzonych danych
                bool poprawneDane = true;
                //jeżeli pole jest puste to też uznajemy że dane są niepoprawne
                if (pole.Text == "")
                {
                    poprawneDane = false;
                }
                if (double.TryParse(pole.Text, out double wynik))
                {
                    if (wynik < 0)
                    {
                        poprawneDane = false; //jeżeli pole zawiera liczbę ujemną to uznajemy że dane są niepoprawne
                    }
                }
                else
                {
                    poprawneDane = false; //jeżeli pole nie zawiera poprawnej liczby to też uznajemy że dane są niepoprawne
                }
                //zmień kolor pola w zależności od poprawności danych
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;

            }
            if (TextBoxNazwaProduktu.Background == Brushes.White &&
               TextBoxCenaProduktu.Background == Brushes.White &&
               TextBoxIloscProduktu.Background == Brushes.White)
            {
                ButtonDodaj.IsEnabled = true; //jeżeli wszystkie pola są poprawne to włącz przycisk "Dodaj produkt"
            }
            else
            {
                ButtonDodaj.IsEnabled = false; //jeżeli którekolwiek pole jest niepoprawne to wyłącz przycisk "Dodaj produkt"
            }
            GenerujPodglad();
        }

        public void GenerujPodglad()
        {
            string podgladProduktu = string.Empty;
            podgladProduktu += $"Nazwa: {TextBoxNazwaProduktu.Text}, \n";
            podgladProduktu += $"Cena: {TextBoxCenaProduktu.Text}, \n";
            podgladProduktu += $"Ilość: {TextBoxIloscProduktu.Text}, \n";
            podgladProduktu += $"Kategoria: {(ComboBoxKategoriaProduktu.SelectedItem as ComboBoxItem)?.Content},\n";
            podgladProduktu += $"Dostępność: {(CheckBoxDostepnoscProduktow.IsChecked == true ? "Dostępny" : "Niedostępny")}";
            EtykietaKomunikat.Text = podgladProduktu;
        }

        private void ButtonDodaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBoxNazwaProduktu.Text))
            {
                MessageBox.Show("Nazwa produktu nie może być pusta!", "Błąd!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string nazwa = TextBoxNazwaProduktu.Text;
            if (double.TryParse(TextBoxCenaProduktu.Text, out double cena) == false || cena < 0)
            {
                MessageBox.Show("Cena nie może być ujemna!", "Błąd!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (int.TryParse(TextBoxIloscProduktu.Text, out int ilosc) == false || ilosc < 0)
            {
                MessageBox.Show("Ilość produktu mosi być liczbą całkowitą nie ujemną!", "Błąd!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //czytamy kategorie  - jako kontent ComboBoxItem na podstawie wybranego elementu ComboBox
            if (ComboBoxKategoriaProduktu.SelectedItem is not ComboBoxItem wybranaPozycja)
            {
                MessageBox.Show("Nie wybrano kategorii produktu!", "Błąd!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string kategoria = wybranaPozycja.Content.ToString() ?? "Brak wybranej kategorii";
            bool dostepny = CheckBoxDostepnoscProduktow.IsChecked == true;
            Product nowyProdukt = new Product(nazwa, cena, kategoria, ilosc, 0);
            nowyProdukt.Dostepny = dostepny;
            produkty.Add(nowyProdukt);

            AktualizujStatystyki();
            WyczyscFormularz();
        }

            private void WyczyscFormularz()
        {
            TextBoxNazwaProduktu.Text = string.Empty;
            TextBoxCenaProduktu.Text = string.Empty;
            TextBoxIloscProduktu.Text = string.Empty;
            ComboBoxKategoriaProduktu.SelectedItem = -1;
            CheckBoxDostepnoscProduktow.IsChecked = false;
            EtykietaKomunikat.Text = string.Empty;
            TextBoxNazwaProduktu.Focus();

        }

        private void OdswiezStatystyki(object sender, RoutedEventArgs e)
        {
            AktualizujStatystyki();
            WyczyscFormularz();
        }

        private void PrzyciskWyczysc_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}