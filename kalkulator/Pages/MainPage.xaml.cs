using kalkulator.Models;
using kalkulator.PageModels;

namespace kalkulator.Pages
{
    public partial class MainPage : ContentPage
    {
        double mnoznik = 1;

        public MainPage()
        {
            InitializeComponent();
        }
            private void zwierzePicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            rasaPicker.Items.Clear();

            string zwierze = zwierzePicker.SelectedItem.ToString();

            if (zwierze == "Pies")
            {
                rasaPicker.Items.Add("Mały pies");
                rasaPicker.Items.Add("Średni pies");
                rasaPicker.Items.Add("Duży pies");
            }
            else if (zwierze == "Kot")
            {
                rasaPicker.Items.Add("Kot domowy");
                rasaPicker.Items.Add("kot perski");
                rasaPicker.Items.Add("Maine Coon");
            }
        }
        private void rasaPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            string rasa = rasaPicker.SelectedItem.ToString();

            switch (rasa)
            {
                case "Mały pies":
                    mnoznik = 6;
                    break;

                case "Średni pies":
                    mnoznik = 7;
                    break;

                case "Duży pies":
                    mnoznik = 8;
                    break;

                case "Kot domowy":
                    mnoznik = 5;
                    break;

                case "kot perski":
                    mnoznik = 6;
                    break;

                case "Maine Coon":
                    mnoznik = 7;
                    break;
            }
        }
        private void Button_Clicked(object sender, EventArgs e)
        {
            if (double.TryParse(wiekEntry.Text, out double wiek))
            {
                double ludzkieLata;

                if (wiek == 1)
                {
                    ludzkieLata = 15;
                }
                else if (wiek == 2)
                {
                    ludzkieLata = 24;
                }
                else
                {
                    ludzkieLata = 24 + (wiek - 2) * mnoznik;
                }

                wynikLabel.Text =
                    $"Ludzkie lata: {ludzkieLata}";
            }
            else
            {
                wynikLabel.Text = "Podaj poprawny wiek";
            }
        }


        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}