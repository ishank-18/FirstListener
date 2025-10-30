using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstListener
{
    public class Constants
    {
        public const string WakeWord = "hey alteryx";
        public static readonly List<string> KnownCommands = new List<string>
        {
            "new workflow",
            "open file",
            "save workflow",
            "exit application",
            "open export",
            "open manage",
            "open report",
            "open settings",
            "open about",
            "open contact",
            "open documentation",
            "add calculator tool",
            "add button tool",
            "add text box tool",
            "add combo box tool",
            "close dialog"
        };

        public static readonly List<string> ToolNames = new List<string>
        {
            "Calculator",
            "Button",
            "TextBox",
            "ComboBox"
        };
    }
}
