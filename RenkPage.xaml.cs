namespace GorselProgramlamaOdev;

public partial class RenkPage : ContentPage
{
    private readonly Random _random = new();
    private string _aktifRenkKodu = "#492F99";

    public RenkPage()
    {
        InitializeComponent();
        RenkGuncelle();
    }

    private void OnRenkSliderChanged(object sender, ValueChangedEventArgs e)
    {
        RenkGuncelle();
    }

    private void RenkGuncelle()
    {
        int r = (int)Math.Round(RedSlider.Value);
        int g = (int)Math.Round(GreenSlider.Value);
        int b = (int)Math.Round(BlueSlider.Value);

        RedLabel.Text = r.ToString();
        GreenLabel.Text = g.ToString();
        BlueLabel.Text = b.ToString();

        _aktifRenkKodu = $"#{r:X2}{g:X2}{b:X2}";
        RenkKoduLabel.Text = _aktifRenkKodu;
        SayfaRoot.BackgroundColor = Color.FromRgb(r, g, b);
    }

    private async void OnKopyalaClicked(object sender, EventArgs e)
    {
        try
        {
            string renkKodu = _aktifRenkKodu;
            await Clipboard.Default.SetTextAsync(renkKodu);
            await DisplayAlertAsync("Kopyalandı", $"{renkKodu}", "Tamam");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Hata", $"Panoya kopyalama yapılamadı: {ex.Message}", "Tamam");
        }
    }

    private void OnRastgeleClicked(object sender, EventArgs e)
    {
        RedSlider.Value = _random.Next(0, 256);
        GreenSlider.Value = _random.Next(0, 256);
        BlueSlider.Value = _random.Next(0, 256);
    }
}