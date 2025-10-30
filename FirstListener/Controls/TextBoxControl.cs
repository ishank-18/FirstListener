using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstListener.Controls
{
    public class TextBoxControl : UserControl
    {
        public TextBoxControl()
        {
            var label = new Label { Text = "Enter text:", Dock = DockStyle.Top };
            var textBox = new TextBox { Dock = DockStyle.Fill };
            this.Controls.Add(textBox);
            this.Controls.Add(label);
            this.Width = 150;
            this.Height = 50;
        }
    }
}
