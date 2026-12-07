using System.Globalization;

namespace GorselProgramlamaOdev;

public partial class KrediPage : ContentPage
{
    public KrediPage()
    {
        InitializeComponent();
        KrediTurPicker.SelectedIndex = 0;
        VadeDegerLabel.Text = $"{(int)Math.Round(VadeSlider.Value)} Ay";
    }

    private void OnKrediTurChanged(object sender, EventArgs e)
    {
        SonuclariSifirla();
    }

    private void OnVadeSliderChanged(object sender, ValueChangedEventArgs e)
    {
        int ay = (int)Math.Round(e.NewValue);
        VadeDegerLabel.Text = $"{ay} Ay";
    }

    private async void OnHesaplaClicked(object sender, EventArgs e)
    {
        try
        {
            if (KrediTurPicker.SelectedIndex < 0 || KrediTurPicker.SelectedItem is not string krediTuru)
            {
                await DisplayAlertAsync("Eksik Bilgi", "Lütfen bir kredi türü seçiniz.", "Tamam");
                return;
            }

            string tutarText = (TutarEntry.Text ?? string.Empty).Trim().Replace(',', '.');
            string faizText = (FaizEntry.Text ?? string.Empty).Trim().Replace(',', '.');

            if (!double.TryParse(tutarText, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
            {
                await DisplayAlertAsync("Hatalı Giriş", "Lütfen geçerli ve sıfırdan büyük bir kredi tutarı giriniz.", "Tamam");
                return;
            }

            if (!double.TryParse(faizText, NumberStyles.Any, CultureInfo.InvariantCulture, out double yillikFaiz) || yillikFaiz <= 0)
            {
                await DisplayAlertAsync("Hatalı Giriş", "Lütfen geçerli ve sıfırdan büyük bir faiz oranı giriniz.", "Tamam");
                return;
            }

            int vade = (int)Math.Round(VadeSlider.Value);
            if (vade < 1)
            {
                await DisplayAlertAsync("Hatalı Vade", "Vade süresi en az 1 ay olmalıdır.", "Tamam");
                return;
            }

            (double kkdf, double bsmv) = GetVergiOranlari(krediTuru);

            double aylikOran = yillikFaiz / 12.0;
            double brutFaiz = (aylikOran + (aylikOran * bsmv) + (aylikOran * kkdf)) / 100.0;

            double carpan = Math.Pow(1 + brutFaiz, vade);
            double taksit = ((carpan * brutFaiz) / (carpan - 1)) * tutar;
            double toplamOdeme = taksit * vade;
            double toplamFaiz = toplamOdeme - tutar;

            AylikTaksitLabel.Text = $"Aylık Taksit: {taksit:N2} TL";
            ToplamOdemeLabel.Text = $"Toplam Ödeme: {toplamOdeme:N2} TL";
            ToplamFaizLabel.Text = $"Toplam Faiz: {toplamFaiz:N2} TL";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Hata", $"Hesaplama sırasında beklenmeyen bir hata oluştu: {ex.Message}", "Tamam");
        }
    }

    private static (double kkdf, double bsmv) GetVergiOranlari(string krediTuru) => krediTuru switch
    {
        "İhtiyaç Kredisi" => (0.15, 0.10),
        "Konut Kredisi" => (0.0, 0.0),
        "Taşıt Kredisi" => (0.15, 0.05),
        "Ticari Kredisi" => (0.0, 0.05),
        _ => (0.0, 0.0)
    };

    private void SonuclariSifirla()
    {
        AylikTaksitLabel.Text = "Aylık Taksit: -";
        ToplamOdemeLabel.Text = "Toplam Ödeme: -";
        ToplamFaizLabel.Text = "Toplam Faiz: -";
    }
}