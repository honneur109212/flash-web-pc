using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace FlashWebPC
{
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
        private readonly TabControl tabControl = new TabControl();
        private readonly TextBox urlInput = new TextBox();
        private readonly CheckBox ecoCheck = new CheckBox();
        private readonly ComboBox favorisBox = new ComboBox();
        private bool modeEcoActif = true;
        private readonly string fichierFavoris = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlashWeb_favoris.txt");

        private string GetHomeHtml()
        {
            return "<!DOCTYPE html><html lang='fr'><head><meta charset='UTF-8'><style>" +
                   "body{font-family:'Segoe UI',sans-serif;margin:0;padding:30px;background:linear-gradient(180deg,#E3F0FF 0%,#F7FAFC 50%);color:#1A202C;display:flex;justify-content:center;}" +
                   ".container{max-width:680px;width:100%;}" +
                   ".header{display:flex;justify-content:space-between;align-items:center;margin-bottom:28px;}" +
                   ".bonjour{color:#2B6CB0;font-size:16px;font-weight:bold;margin:0;}" +
                   ".titre{font-size:26px;font-weight:800;margin:6px 0 0 0;}" +
                   ".globe{font-size:52px;}" +
                   ".shortcuts{display:flex;justify-content:space-between;text-align:center;margin-bottom:28px;}" +
                   ".shortcut{text-decoration:none;color:#2D3748;font-size:13px;font-weight:600;width:18%;}" +
                   ".icon{width:54px;height:54px;border-radius:14px;display:flex;align-items:center;justify-content:center;margin:0 auto 8px;font-size:24px;font-weight:bold;color:white;box-shadow:0 3px 8px rgba(0,0,0,0.1);}" +
                   ".eco-card{background:#EBF4FF;border:1px solid #BEE3F8;border-radius:16px;padding:18px;display:flex;align-items:center;margin-bottom:28px;}" +
                   ".eco-title{font-weight:bold;font-size:16px;color:#2A4365;margin:0 0 4px 0;}" +
                   ".eco-desc{font-size:13px;color:#4A5568;margin:0;}" +
                   ".news-item{background:white;border-radius:12px;padding:14px;display:flex;gap:14px;margin-bottom:12px;box-shadow:0 2px 5px rgba(0,0,0,0.05);text-decoration:none;color:inherit;}" +
                   ".news-thumb{width:56px;height:56px;border-radius:10px;background:#EDF2F7;display:flex;align-items:center;justify-content:center;font-size:26px;}" +
                   ".news-title{font-size:14px;font-weight:bold;margin:0 0 4px 0;}" +
                   ".news-meta{font-size:12px;color:#718096;margin:0;}" +
                   "</style></head><body><div class='container'>" +
                   "<div class='header'><div><p class='bonjour'>Bonjour</p><h1 class='titre'>Que souhaitez-vous explorer aujourd'hui ?</h1></div><div class='globe'>⚡</div></div>" +
                   "<div class='shortcuts'>" +
                   "<a class='shortcut' href='https://google.com'><div class='icon' style='background:#fff;color:#EA4335;'>G</div>Google</a>" +
                   "<a class='shortcut' href='https://youtube.com'><div class='icon' style='background:#FF0000;'>▶</div>YouTube</a>" +
                   "<a class='shortcut' href='https://facebook.com'><div class='icon' style='background:#1877F2;'>f</div>Facebook</a>" +
                   "<a class='shortcut' href='https://whatsapp.com'><div class='icon' style='background:#25D366;'>💬</div>WhatsApp</a>" +
                   "<a class='shortcut' href='https://google.com'><div class='icon' style='background:#38A169;'>📈</div>Bourses</a>" +
                   "</div>" +
                   "<div class='eco-card'><div style='display:flex;gap:12px;align-items:center;'><div style='font-size:28px;'>🍃</div><div><p class='eco-title'>Mode Éco (Petite connexion)</p><p class='eco-desc'>Cochez Mode Éco en haut à droite pour bloquer les images lourdes et accélérer le chargement.</p></div></div></div>" +
                   "<h3>À la une</h3>" +
                   "<a class='news-item' href='https://google.com'><div class='news-thumb'>💻</div><div><p class='news-title'>FlashWeb PC : navigation multi-onglets ultra-rapide</p><p class='news-meta'>Technologie • Mode Éco intégré</p></div></a>" +
                   "<a class='news-item' href='https://google.com'><div class='news-thumb'>⚡</div><div><p class='news-title'>Astuces pour réduire sa consommation de mégas</p><p class='news-meta'>Conseils • Réseau</p></div></a>" +
                   "</div></body></html>";
        }

        public BrowserForm()
        {
            Text = "FlashWeb PC";
            Width = 1200;
            Height = 780;
            StartPosition = FormStartPosition.CenterScreen;

            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6), BackColor = Color.FromArgb(227, 240, 255) };

            Button btnBack = new Button { Text = "←", Dock = DockStyle.Left, Width = 36, FlatStyle = FlatStyle.Flat };
            Button btnForward = new Button { Text = "→", Dock = DockStyle.Left, Width = 36, FlatStyle = FlatStyle.Flat };
            Button btnReload = new Button { Text = "↻", Dock = DockStyle.Left, Width = 36, FlatStyle = FlatStyle.Flat };
            Button btnHome = new Button { Text = "🏠", Dock = DockStyle.Left, Width = 36, FlatStyle = FlatStyle.Flat };
            Button btnNewTab = new Button { Text = "+ Onglet", Dock = DockStyle.Left, Width = 72, FlatStyle = FlatStyle.Flat, BackColor = Color.White };
            Button btnCloseTab = new Button { Text = "✕", Dock = DockStyle.Left, Width = 32, FlatStyle = FlatStyle.Flat };

            Button btnAddFav = new Button { Text = "⭐", Dock = DockStyle.Right, Width = 36, FlatStyle = FlatStyle.Flat };
            favorisBox.Dock = DockStyle.Right;
            favorisBox.Width = 150;
            favorisBox.DropDownStyle = ComboBoxStyle.DropDownList;

            ecoCheck.Text = "🍃 Mode Éco";
            ecoCheck.Checked = true;
            ecoCheck.AutoSize = true;
            ecoCheck.Padding = new Padding(8, 5, 6, 0);
            ecoCheck.Dock = DockStyle.Right;
            ecoCheck.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ecoCheck.ForeColor = Color.FromArgb(43, 108, 176);

            urlInput.Dock = DockStyle.Fill;
            urlInput.Font = new Font("Segoe UI", 11F);
            urlInput.PlaceholderText = "Rechercher ou entrer une adresse web...";

            topBar.Controls.Add(urlInput);
            topBar.Controls.Add(btnAddFav);
            topBar.Controls.Add(favorisBox);
            topBar.Controls.Add(ecoCheck);
            topBar.Controls.Add(btnCloseTab);
            topBar.Controls.Add(btnNewTab);
            topBar.Controls.Add(btnHome);
            topBar.Controls.Add(btnReload);
            topBar.Controls.Add(btnForward);
            topBar.Controls.Add(btnBack);

            tabControl.Dock = DockStyle.Fill;
            Controls.Add(tabControl);
            Controls.Add(topBar);

            ChargerFavoris();

            btnBack.Click += (s, e) => { var w = GetCurrentWebView(); if (w != null && w.CoreWebView2 != null && w.CanGoBack) w.GoBack(); };
            btnForward.Click += (s, e) => { var w = GetCurrentWebView(); if (w != null && w.CoreWebView2 != null && w.CanGoForward) w.GoForward(); };
            btnReload.Click += (s, e) => { var w = GetCurrentWebView(); if (w != null && w.CoreWebView2 != null) w.Reload(); };
            btnHome.Click += (s, e) => { var w = GetCurrentWebView(); if (w != null && w.CoreWebView2 != null) { urlInput.Text = ""; w.NavigateToString(GetHomeHtml()); } };
            btnNewTab.Click += (s, e) => AjouterOnglet();
            btnCloseTab.Click += (s, e) => { if (tabControl.TabPages.Count > 1 && tabControl.SelectedTab != null) tabControl.TabPages.Remove(tabControl.SelectedTab); };

            btnAddFav.Click += (s, e) => {
                string url = urlInput.Text.Trim();
                if (!string.IsNullOrEmpty(url) && !favorisBox.Items.Contains(url))
                {
                    favorisBox.Items.Add(url);
                    File.AppendAllLines(fichierFavoris, new[] { url });
                    MessageBox.Show("Site ajouté aux favoris !", "FlashWeb PC");
                }
            };

            favorisBox.SelectedIndexChanged += (s, e) => { if (favorisBox.SelectedIndex > 0 && favorisBox.SelectedItem != null) ChargerUrl(favorisBox.SelectedItem.ToString()); };
            ecoCheck.CheckedChanged += (s, e) => { modeEcoActif = ecoCheck.Checked; var w = GetCurrentWebView(); if (w != null && w.CoreWebView2 != null) w.Reload(); };
            tabControl.SelectedIndexChanged += (s, e) => {
                var w = GetCurrentWebView();
                if (w != null && w.Source != null)
                {
                    string src = w.Source.ToString();
                    urlInput.Text = (src.StartsWith("about:") || src.StartsWith("data:")) ? "" : src;
                }
            };

            urlInput.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ChargerUrl(urlInput.Text); } };
            Load += (s, e) => AjouterOnglet();
        }

        private WebView2 GetCurrentWebView()
        {
            if (tabControl.SelectedTab != null && tabControl.SelectedTab.Controls.Count > 0)
                return tabControl.SelectedTab.Controls[0] as WebView2;
            return null;
        }

        private async void AjouterOnglet()
        {
            TabPage page = new TabPage("Accueil");
            WebView2 wv = new WebView2 { Dock = DockStyle.Fill };
            page.Controls.Add(wv);
            tabControl.TabPages.Add(page);
