using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace graphmap
{
    public partial class MapForm : Form
    {
        public MapForm(string searchTerm)
        {
            InitializeComponent();
            this.Text = $"Map Search: {searchTerm}";

            InitializeWebView(searchTerm);
        }

        private async void InitializeWebView(string searchTerm)
        {
            try
            {
                await webView21.EnsureCoreWebView2Async(null);
                string query = Uri.EscapeDataString(searchTerm);
                string mapUrl = $"https://www.google.com/maps/search/?api=1&query={query}";
                webView21.Source = new Uri(mapUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load the map: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void webView21_Click(object sender, EventArgs e)
        {

        }

        // NOTE: If you have an empty constructor (like public MapForm() { InitializeComponent(); }), 
        // you must remove it or ensure the one above is also present.
    }
}
