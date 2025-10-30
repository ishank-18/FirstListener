using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstListener.Controls
{
    public class ComboBoxControl : UserControl
    {
        public ComboBoxControl()
        {
            var label = new Label { Text = "Choose option:", Dock = DockStyle.Top };
            var comboBox = new ComboBox { Dock = DockStyle.Fill };
            comboBox.Items.AddRange(new string[] { "Option 1", "Option 2", "Option 3" });
            this.Controls.Add(comboBox);
            this.Controls.Add(label);
            this.Width = 150;
            this.Height = 50;
        }
    }
}
