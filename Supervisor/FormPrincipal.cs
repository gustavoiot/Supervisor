using Microsoft.Web.WebView2.Core;
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Supervisor
{
    public partial class FormPrincipal : Form
    {
        private const double LatitudeInicial = -21.2083;
        private const double LongitudeInicial = -50.4247;

        public FormPrincipal()
        {
            InitializeComponent();
            this.Load += FormPrincipal_Load;
        }

        private async void FormPrincipal_Load(object sender, EventArgs e)
        {
            await InicializarMapaAsync();
        }

        private async Task InicializarMapaAsync()
        {
            try
            {
                if (webViewMapa.CoreWebView2 == null)
                {
                    var env = await CoreWebView2Environment.CreateAsync();
                    await webViewMapa.EnsureCoreWebView2Async(env);

                    webViewMapa.CoreWebView2.Settings.IsStatusBarEnabled = false;
                    webViewMapa.CoreWebView2.Settings.IsZoomControlEnabled = false;
                    webViewMapa.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = true;
                    webViewMapa.CoreWebView2.Settings.IsWebMessageEnabled = false;
                }

                NavegarMapa(LatitudeInicial, LongitudeInicial, "Ponto Inicial");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nao foi possivel inicializar o mapa: {ex.Message}", "Mapa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NavegarMapa(double lat, double lng, string tituloMarcador)
        {
            webViewMapa.NavigateToString(GerarMapaSimples(lat, lng, tituloMarcador));
        }

        private string GerarMapaSimples(double lat, double lng, string tituloMarcador)
        {
            string latStr = lat.ToString(CultureInfo.InvariantCulture);
            string lngStr = lng.ToString(CultureInfo.InvariantCulture);
            string tituloSeguro = (tituloMarcador ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'");

            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <link rel='stylesheet' href='https://unpkg.com/leaflet/dist/leaflet.css' />
    <script src='https://unpkg.com/leaflet/dist/leaflet.js'></script>
    <style>
        html, body, #map {{
            height: 100%;
            margin: 0;
            padding: 0;
        }}
    </style>
</head>
<body>
    <div id='map'></div>
    <script>
        const latitude = {latStr};
        const longitude = {lngStr};
        const map = L.map('map').setView([latitude, longitude], 13);

        L.tileLayer('https://tile.openstreetmap.org/{{z}}/{{x}}/{{y}}.png', {{
            maxZoom: 19,
            attribution: '&copy; OpenStreetMap contributors'
        }}).addTo(map);

        const marker = L.marker([latitude, longitude]).addTo(map)
            .bindPopup('{tituloSeguro}')
            .openPopup();

        const grupo = L.featureGroup([marker]);
        map.fitBounds(grupo.getBounds(), {{ padding: [30, 30], maxZoom: 15 }});
        window.addEventListener('resize', () => map.invalidateSize());
        setTimeout(() => map.invalidateSize(), 300);
    </script>
</body>
</html>";
        }

        private async void BotaoMapa_Click(object sender, EventArgs e)
        {
            if (webViewMapa.CoreWebView2 != null)
            {
                NavegarMapa(LatitudeInicial, LongitudeInicial, "Ponto Inicial");
            }
            else
            {
                await InicializarMapaAsync();
            }
        }

        private void BotaoConfig_Click(object sender, EventArgs e)
        {
            using (FormConfig formConfig = new FormConfig(this))
            {
                formConfig.StartPosition = FormStartPosition.CenterParent;
                formConfig.ShowDialog(this);
            }
        }

        public void AtualizarStatusDataCall(bool conectado)
        {
            statusDataCallPictureBox.Image = conectado
                ? Properties.Resources.OnlineIcon
                : Properties.Resources.OfflineIcon;
        }
    }
}
