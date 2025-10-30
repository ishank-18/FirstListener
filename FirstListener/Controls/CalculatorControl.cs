using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstListener.Controls
{
    public class CalculatorControl : UserControl
    {
        private TextBox display;
        private TableLayoutPanel buttons;
        private string current = "";

        public CalculatorControl()
        {
            this.Width = 200;
            this.Height = 250;

            display = new TextBox
            {
                Dock = DockStyle.Top,
                ReadOnly = true,
                TextAlign = HorizontalAlignment.Right
            };

            buttons = new TableLayoutPanel
            {
                RowCount = 4,
                ColumnCount = 4,
                Dock = DockStyle.Fill
            };

            string[] keys = { "7", "8", "9", "+", "4", "5", "6", "-", "1", "2", "3", "*", "0", "C", "=", "/" };
            foreach (var key in keys)
            {
                var btn = new Button
                {
                    Text = key,
                    Dock = DockStyle.Fill
                };
                btn.Click += Button_Click;
                buttons.Controls.Add(btn);
            }

            this.Controls.Add(buttons);
            this.Controls.Add(display);
        }

        private void Button_Click(object sender, EventArgs e)
        {
            var key = (sender as Button).Text;

            if (key == "C")
            {
                current = "";
            }
            else if (key == "=")
            {
                try
                {
                    current = new DataTable().Compute(current, null).ToString();
                }
                catch
                {
                    current = "Error";
                }
            }
            else
            {
                current += key;
            }

            display.Text = current;
        }
    }
}
