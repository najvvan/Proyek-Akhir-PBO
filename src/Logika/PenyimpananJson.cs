using System;
using System.IO;
using System.Text.Json;

namespace DapurPecahan.Logika
{
    public class PenyimpananJson : IPenyimpanan
    {
        private readonly string _lokasiFile;
        private static readonly JsonSerializerOptions _opsiJson = new()
        {
            WriteIndented = true
        };

        public PenyimpananJson()
            : this(BuatLokasiDefault())
        {
        }

        public PenyimpananJson(string lokasiFile)
        {
            if (string.IsNullOrWhiteSpace(lokasiFile))
                throw new ArgumentException("Lokasi file penyimpanan tidak boleh kosong.", nameof(lokasiFile));

            _lokasiFile = lokasiFile;
        }

        public void SimpanProgres(ProgresPemain progres)
        {
            if (progres is null)
                throw new ArgumentNullException(nameof(progres));

            string? folder = Path.GetDirectoryName(_lokasiFile);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string json = JsonSerializer.Serialize(progres, _opsiJson);
            File.WriteAllText(_lokasiFile, json);
        }

        public ProgresPemain? MuatProgres()
        {
            if (!File.Exists(_lokasiFile))
                return null;

            try
            {
                string json = File.ReadAllText(_lokasiFile);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                return JsonSerializer.Deserialize<ProgresPemain>(json, _opsiJson);
            }
            catch (JsonException)
            {
                return null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        private static string BuatLokasiDefault()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "DapurPecahan", "progres.json");
        }
    }
}