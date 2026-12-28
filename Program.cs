using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace FlashWebPC;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new BrowserForm());
    }
}

public class BrowserForm : Form
{
    private readonly WebView2 webView = new WebView2();
    private readonly TextBox urlInput = new TextBox();
    private readonly CheckBox ecoCheck = new CheckBox();
    private bool modeEcoActif = true;

    private const string HomeHtml = """
    <!DOCTYPE html>
    <html lang="fr">
    <head>
    <meta charset="UTF-8">
    <style>
      body { font-family: 'Segoe UI', sans-serif; margin: 0; padding: 30px; background: linear-gradient(180deg, #E3F0FF 0%, #F7FAFC 50%); color: #1A202C; display: flex; justify-content: center; }
      .container { max-width: 680px; width: 100%; }
      .header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 28px; }
      .bonjour { color: #2B6CB0; font-size: 16px; font-weight: bold; margin: 0; }
      .titre { font-size: 26px; font-weight: 800; margin: 6px 0 0 0; }
      .globe { font-size: 52px; }
      .shortcuts { display: flex; justify-content: space-between; text-align: center; margin-bottom: 28px; }
      .shortcut { text-decoration: none; color: #2D3748; font-size: 13px; font-weight: 600; width: 18%; transition: transform .15s; }
      .shortcut:hover { transform: translateY(-3px); }
      .icon { width: 54px; height: 54px; border-radius: 14px; display: flex; align-items: center; justify-content: center; margin: 0 auto 8px; font-size: 24px; font-weight: bold; color: white; box-shadow: 0 3px 8px rgba(0,0,0,0.1); }
      .eco-card { background: #EBF4FF; border: 1px solid #BEE3F8; border-radius: 16px; padding: 18px; display: flex; align-items: center; justify-content: space-between; margin-bottom: 28px; }
      .eco-title { font-weight: bold; font-size: 16px; color: #2A4365; margin: 0 0 4px 0; }
      .eco-desc { font-size: 13px; color: #4A5568; margin: 0; }
      .news-header h3 { margin: 0 0 14px 0; font-size: 17px; }
      .news-item { background: white; border-radius: 12px; padding: 14px; display: flex; gap: 14px; margin-bottom: 12px; box-shadow: 0 2px 5px rgba(0,0,0,0.05); text-decoration: none; color: inherit; }
      .news-thumb { width: 56px; height: 56px; border-radius: 10px; background: #EDF2F7; display: flex; align-items: center; justify-content: center; font-size: 26px; }
      .news-title { font-size: 14px; font-weight: bold; margin: 0 0 4px 0; }
      .news-meta { font-size: 12px; color: #718096; margin: 0; }
    </style>
    </head>
    <body>
      <div class="container">
        <div class="header">
          <div>
            <p class="bonjour">Bonjour</p>
            <h1 class="titre">Que souhaitez-vous explorer aujourd'hui ?</h1>
          </div>
          <div class="globe">🌐</div>
        </div>
        <div class="shortcuts">
          <a class="shortcut" href="https://google.com"><div class="icon" style="background:#fff;color:#EA4335;">G</div>Google</a>
          <a class="shortcut" href="https://youtube.com"><div class="icon" style="background:#FF0000;">▶</div>YouTube</a>
          <a class="shortcut" href="https://facebook.com"><div class="icon" style="background:#1877F2;">f</div>Facebook</a>
          <a class="shortcut" href="https://whatsapp.com"><div class="icon" style="background:#25D366;">💬</div>WhatsApp</a>
          <a class="shortcut" href="https://google.com"><div class="icon" style="background:#38A169;">📈</div>Bourses</a>
        </div>
        <div class="eco-card">
          <div style="display:flex; gap:12px; align-items:center;">
            <div style="font-size:28px;">🍃</div>
            <div>
              <p class="eco-title">Mode Éco (Petite connexion)</p>
              <p class="eco-desc">Utilisez la case « Mode Éco » en haut à droite pour bloquer les images lourdes et accélérer le chargement.</p>
            </div>
          </div>
        </div>
        <div class="news-header"><h3>À la une</h3></div>
        <a class="news-item" href="https://google.com">
          <div class="news-thumb">💻</div>
          <div><p class="news-title">FlashWeb PC : navigation ultra-rapide sur petite connexion</p><p class="news-meta">Technologie • Mode Éco prêt</p></div>
        </a>
        <a class="news-item" href="https://google.com">
          <div class="news-thumb">⚡</div>
          <div><p class="news-title">Astuces pour réduire sa consommation de mégas sur ordinateur</p><p class="news-meta">Conseils • Réseau</p></div>
        </a>
      </div>
    </body>
    </html>
    """;

    public BrowserForm()
    {
        Text = "FlashWeb PC";
        Width = 1150;
        Height = 760;
        StartPosition = FormStartPosition.CenterScreen;

        Panel topBar = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(6), BackColor = Color.FromArgb(227, 240, 255) };

        Button btnBack = new Button { Text = "←", Dock = DockStyle.Left, Width = 38, FlatStyle = FlatStyle.Flat };
        Button btnForward = new Button { Text = "→", Dock = DockStyle.Left, Width = 38, FlatStyle = FlatStyle.Flat };
        Button btnReload = new Button { Text = "↻", Dock = DockStyle.Left, Width = 38, FlatStyle = FlatStyle.Flat };
        Button btnHome = new Button { Text = "🏠", Dock = DockStyle.Left, Width = 38, FlatStyle = FlatStyle.Flat };

        ecoCheck.Text = "🍃 Mode Éco";
        ecoCheck.Checked = true;
        ecoCheck.Dock = DockStyle.Right;
        ecoCheck.Width = 105;
        ecoCheck.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        ecoCheck.ForeColor = Color.FromArgb(43, 108, 176);

        urlInput.Dock = DockStyle.Fill;
        urlInput.Font = new Font("Segoe UI", 11F);
        urlInput.PlaceholderText = "Rechercher ou entrer une adresse web...";

        topBar.Controls.Add(urlInput);
        topBar.Controls.Add(ecoCheck);
        topBar.Controls.Add(btnHome);
        topBar.Controls.Add(btnReload);
        topBar.Controls.Add(btnForward);
        topBar.Controls.Add(btnBack);

        webView.Dock = DockStyle.Fill;
        Controls.Add(webView);
        Controls.Add(topBar);

        btnBack.Click += (s, e) => { if (webView.CanGoBack) webView.GoBack(); };
        btnForward.Click += (s, e) => { if (webView.CanGoForward) webView.GoForward(); };
        btnReload.Click += (s, e) => webView.Reload();
        btnHome.Click += (s, e) => { urlInput.Text = ""; webView.NavigateToString(HomeHtml); };

        ecoCheck.CheckedChanged += (s, e) => {
            modeEcoActif = ecoCheck.Checked;
            webView.Reload();
        };

        urlInput.KeyDown += (s, e) => {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ChargerUrl(urlInput.Text);
            }
        };

        Load += async (s, e) => {
            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.Image);
            webView.CoreWebView2.WebResourceRequested += (sender, args) => {
                if (modeEcoActif)
                {
                    args.Response = webView.CoreWebView2.Environment.CreateWebResourceResponse(null, 403, "Blocked", "");
                }
            };
            webView.SourceChanged += (sender, args) => {
                string src = webView.Source.ToString();
                if (!src.StartsWith("about:") && !src.StartsWith("data:"))
                    urlInput.Text = src;
            };
            webView.NavigateToString(HomeHtml);
        };
    }

    private void ChargerUrl(string saisie)
    {
        string url = saisie.Trim();
        if (string.IsNullOrEmpty(url)) return;
        if (!url.StartsWith("http://") && !url.StartsWith("https://"))
        {
            url = url.Contains('.') ? "https://" + url : "https://google.com" + Uri.EscapeDataString(url);
        }
        webView.CoreWebView2.Navigate(url);
    }
}
