using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows;

namespace AppAutofactory
{
    //AQUESTA CLASSE SERVEIX PER COMUNICAR-SE AMB EL SERVIDOR JASPER I DESCARREGAR ELS INFORMES
    public static class ServeiInformes
    {
        private static readonly string urlJRS = "http://10.2.28.173:8080/jasperserver";
        private static readonly string usuariJRS = "jasperadmin";
        private static readonly string pwdJRS = "jasperadmin";

        public static async Task DescarregarInformeProducte(string codiProducte)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var authBytes = Encoding.UTF8.GetBytes($"{usuariJRS}:{pwdJRS}");
                    var authHeader = Convert.ToBase64String(authBytes);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeader);


                    string pathAlFitxer = "/Reports/BOM_Producte.pdf";
                    string urlFinal = $"{urlJRS}/rest_v2/reports{pathAlFitxer}?P_CODI_PRODUCTE={codiProducte}";

                    HttpResponseMessage resposta = await client.GetAsync(urlFinal);

                    if (resposta.IsSuccessStatusCode)
                    {
                        string carpetaDesti = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InformesGenerats");
                        if (!Directory.Exists(carpetaDesti)) Directory.CreateDirectory(carpetaDesti);

                        string nomFitxer = Path.Combine(carpetaDesti, $"BOM_{codiProducte}.pdf");

                        using (var streamEntrada = await resposta.Content.ReadAsStreamAsync())
                        using (var streamSortida = new FileStream(nomFitxer, FileMode.Create))
                        {
                            await streamEntrada.CopyToAsync(streamSortida);
                        }

                        Process.Start(new ProcessStartInfo(nomFitxer) { UseShellExecute = true });
                    }
                    else
                    {
                        MessageBox.Show($"Error del servidor Jasper: {resposta.StatusCode}\nURL: {urlFinal}", "Error JRS", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de connexió: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}