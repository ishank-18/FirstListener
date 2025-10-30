using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstListener.Dialogs
{
    public partial class ExportForm : Form
    {
        public ExportForm()
        {
            this.Text = "Export";
            this.Width = 300;
            this.Height = 200;

            var label = new Label
            {
                Text = "Export options will appear here.",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            var closeButton = new Button
            {
                Text = "Close",
                Dock = DockStyle.Bottom
            };
            closeButton.Click += (s, e) => this.Close();

            this.Controls.Add(label);
            this.Controls.Add(closeButton);
        }
    }
}
