using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstListener.Controls
{
    public class ButtonControl : UserControl
    {
        public ButtonControl()
        {
            var button = new Button
            {
                Text = "Click Me",
                Dock = DockStyle.Fill
            };
            button.Click += (s, e) => MessageBox.Show("Button clicked!");
            this.Controls.Add(button);
            this.Width = 100;
            this.Height = 40;
        }
    }
}
