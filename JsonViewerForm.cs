using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CryptoMonitor
{
    public partial class JsonViewerForm : Form
    {
        public JsonViewerForm(string json, string caption)
        {
            InitializeComponent();
            this.Text = caption;
            LoadJson(json);
        }

        private void LoadJson(string json)
        {
            try
            {
                var parsed = JToken.Parse(json);
                txtJson.Text = parsed.ToString(Formatting.Indented);
            } catch
            {
                txtJson.Text = json;
            }

            txtJson.Select(0, 0);
        }
    }
}