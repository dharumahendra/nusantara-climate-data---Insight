using System.Drawing.Drawing2D;

namespace Junpro_Project;

// Grafik kolom titik (desain NADI), berasal dari grafik batang desain praktik. Format label nilai
// diterima dari luar supaya tidak terikat satu indikator saja, dan nilai
// negatif digambar ke bawah garis nol (tren nyata bisa turun).
public sealed class GrafikBatangPanel : Panel
{
    private readonly string[] label;
    private readonly double[] nilai;
    private readonly Color warnaTeks;
    private readonly Func<double, string> format;

    public GrafikBatangPanel(string[] label, double[] nilai, Color warnaBatang,
                             Color warnaTeks, Func<double, string> format)
    {
        this.label = label;
        this.nilai = nilai;
        this.warnaTeks = warnaTeks;
        this.format = format;
        BackColor = Color.White;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    // Desain NADI: kolom titik-titik. Titik bawah teal, tengah kuning, atas oranye,
    // sehingga kenaikan terlihat "memanas". Nilai negatif digambar ke bawah garis nol.
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        // Grafik sudah berada di dalam kartu putih: tanpa bingkai kedua (desain).
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        const int jarak = 11, diameter = 8, titikPerBaris = 4, tinggiLabel = 20;
        int padKiriKanan = 24, padAtas = 8, padBawah = 30;
        int n = nilai.Length;
        int slot = (Width - padKiriKanan * 2) / n;

        // Tanda tiap kolom mengikuti nilai yang sudah dibulatkan (sama dengan labelnya), jadi
        // nilai yang tampil "+0,0" tidak digambar ke bawah. Nilai nol tetap satu baris di atas garis nol.
        double[] bulat = nilai.Select(v => Math.Round(v, 1, MidpointRounding.AwayFromZero)).ToArray();
        bool adaNegatif = bulat.Any(v => v < 0);
        double atas = Math.Max(0, bulat.Max());
        double bawah = Math.Min(0, bulat.Min());
        double rentang = atas - bawah;
        if (rentang <= 0) rentang = 1;

        // Ruang label nilai disisakan di atas (kolom naik) dan di bawah (kolom turun), di luar
        // area titik, supaya label tidak menabrak titik maupun label tahun di dasar grafik.
        int ruangAtas = tinggiLabel + jarak;                 // label + satu baris untuk nilai nol
        int ruangBawah = adaNegatif ? tinggiLabel + 4 : 0;
        int dasarArea = Height - padBawah - 6;
        int tinggiArea = Math.Max(jarak, dasarArea - padAtas - ruangAtas - ruangBawah);
        int barisMaks = Math.Max(1, tinggiArea / jarak);
        int yNol = padAtas + ruangAtas + (int)Math.Round(tinggiArea * (atas / rentang));

        Color teal = Color.FromArgb(130, 208, 212);
        using Font fTahun = Tema.Huruf(9);
        using Font fNilai = Tema.Huruf(8.5f, FontStyle.Bold);
        for (int i = 0; i < n; i++)
        {
            bool negatif = bulat[i] < 0;
            int baris = Math.Max(1, (int)Math.Round(barisMaks * Math.Abs(bulat[i]) / rentang));
            int x0 = padKiriKanan + i * slot + (slot - titikPerBaris * jarak) / 2;

            for (int r = 0; r < baris; r++)
            {
                double posisi = (double)r / barisMaks;
                Color warna = negatif || posisi < 0.4 ? teal : posisi < 0.7 ? Tema.Kuning : Tema.OranyeTerang;
                int y = negatif ? yNol + 3 + r * jarak : yNol - (r + 1) * jarak;
                using SolidBrush br = new SolidBrush(warna);
                for (int k = 0; k < titikPerBaris; k++)
                    g.FillEllipse(br, x0 + k * jarak, y, diameter, diameter);
            }

            int tinggiKolom = baris * jarak;
            int yLabel = negatif ? yNol + 3 + tinggiKolom + 2 : yNol - tinggiKolom - tinggiLabel;
            bool terakhir = i == n - 1;
            Rectangle kotakLabel = new Rectangle(x0 - 20, yLabel, titikPerBaris * jarak + 40, 18);
            TextRenderer.DrawText(g, format(nilai[i]), fNilai, kotakLabel, terakhir ? Tema.OranyeTua : warnaTeks,
                TextFormatFlags.HorizontalCenter);
            TextRenderer.DrawText(g, label[i], fTahun,
                new Rectangle(x0 - 20, Height - padBawah + 6, titikPerBaris * jarak + 40, 18), warnaTeks,
                TextFormatFlags.HorizontalCenter);
        }

        // Garis nol tipis, agar kolom naik dan turun terbaca dari acuan yang sama.
        if (adaNegatif)
        {
            using Pen garisNol = new Pen(Tema.Garis);
            g.DrawLine(garisNol, padKiriKanan - 8, yNol + 1, Width - padKiriKanan + 8, yNol + 1);
        }
    }
}
