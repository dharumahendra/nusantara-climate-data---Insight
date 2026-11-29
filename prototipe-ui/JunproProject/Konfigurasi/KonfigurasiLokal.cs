using System.Reflection;
using System.Text.Json;

namespace Junpro_Project;

// Membaca appsettings.local.json di folder aplikasi (PRD §11.5). File ini tidak
// ikut di-commit karena memuat rahasia (password database, API key).
//
// Urutan pencarian tiap kunci:
//   1. appsettings.local.json di samping NADI.exe (bila ada dan kuncinya terisi);
//   2. konfigurasi yang ditanam ke NADI.exe saat build paket rilis
//      (buat-paket.ps1 -KonfigTertanam), agar exe langsung tersambung tanpa berkas lain.
public static class KonfigurasiLokal
{
    public const string NamaFile = "appsettings.local.json";
    public const string NamaResourceTertanam = "konfigurasi-tertanam";

    private static readonly Lazy<string?> jsonTertanam = new(BacaResourceTertanam);

    public static string? ConnectionStringNadi() => Baca("ConnectionStrings", "Nadi");

    public static string? ApiKeyGemini() => Baca("Gemini", "ApiKey");

    public static bool AdaKonfigurasiTertanam => jsonTertanam.Value != null;

    public static string? Baca(string bagian, string kunci) =>
        BacaBerlapis(Path.Combine(AppContext.BaseDirectory, NamaFile), jsonTertanam.Value, bagian, kunci);

    // Nilai dari file menang; bila file tidak ada atau kuncinya kosong, pakai nilai tertanam.
    public static string? BacaBerlapis(string pathFile, string? jsonCadangan, string bagian, string kunci)
    {
        string? dariFile = BacaDari(pathFile, bagian, kunci);
        if (!string.IsNullOrWhiteSpace(dariFile)) return dariFile;
        return jsonCadangan == null ? dariFile : BacaDariJson(jsonCadangan, bagian, kunci);
    }

    // Mengembalikan null bila file atau kuncinya tidak ada. File yang bukan JSON
    // valid melempar JsonException agar pemanggil bisa memberi pesan yang jelas.
    public static string? BacaDari(string path, string bagian, string kunci) =>
        File.Exists(path) ? BacaDariJson(File.ReadAllText(path), bagian, kunci) : null;

    public static string? BacaDariJson(string json, string bagian, string kunci)
    {
        using JsonDocument dokumen = JsonDocument.Parse(json);
        return dokumen.RootElement.TryGetProperty(bagian, out JsonElement isiBagian) &&
               isiBagian.ValueKind == JsonValueKind.Object &&
               isiBagian.TryGetProperty(kunci, out JsonElement nilai) &&
               nilai.ValueKind == JsonValueKind.String
            ? nilai.GetString()
            : null;
    }

    private static string? BacaResourceTertanam()
    {
        using Stream? aliran = Assembly.GetExecutingAssembly().GetManifestResourceStream(NamaResourceTertanam);
        if (aliran == null) return null;
        using StreamReader pembaca = new(aliran);
        return pembaca.ReadToEnd();
    }
}
