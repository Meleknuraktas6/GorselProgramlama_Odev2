namespace GorselProgramlamaOdev;

public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();
        VkiHesaplaVeGuncelle();
    }

    private void OnVkiDegeriDegisti(object sender, ValueChangedEventArgs e)
    {
        VkiHesaplaVeGuncelle();
    }

    private void VkiHesaplaVeGuncelle()
    {
        try
        {
            double kilo = Math.Round(KiloSlider.Value, 1);
            double boyCm = Math.Round(BoySlider.Value, 1);

            KiloLabel.Text = $"{kilo:F1} kg";
            BoyLabel.Text = $"{boyCm:F1} cm";

            double boyMetre = boyCm / 100.0;
            if (boyMetre <= 0)
            {
                VkiDegerLabel.Text = "VKİ: -";
                VkiKategoriLabel.Text = "Geçersiz boy değeri";
                return;
            }

            double vki = kilo / (boyMetre * boyMetre);
            VkiDegerLabel.Text = $"VKİ: {vki:F2}";
            VkiKategoriLabel.Text = GetVkiKategori(vki);
        }
        catch (Exception ex)
        {
            VkiDegerLabel.Text = "VKİ: Hata";
            VkiKategoriLabel.Text = ex.Message;
        }
    }

    private static string GetVkiKategori(double vki)
    {
        if (vki < 16.0) return "İleri Düzeyde Zayıf";
        if (vki < 17.0) return "Orta Düzeyde Zayıf";
        if (vki < 18.5) return "Hafif Düzeyde Zayıf";
        if (vki < 25.0) return "Normal Kilolu";
        if (vki < 30.0) return "Hafif Şişman / Fazla Kilolu";
        if (vki < 35.0) return "1. Derecede Obez";
        if (vki < 40.0) return "2. Derecede Obez";
        return "3. Derecede Obez / Morbid Obez";
    }
}