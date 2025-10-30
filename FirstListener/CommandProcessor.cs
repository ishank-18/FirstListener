using FuzzySharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FirstListener
{
    /// <summary>
    /// The CommandProcessor class in the FirstListener application is responsible for interpreting and executing user commands, 
    /// typically received as text (such as from voice recognition). 
    /// It loads a set of command phrases and their associated actions from an XML file, 
    /// uses fuzzy string matching (via FuzzySharp) to find the best match for a given input, and then triggers the corresponding functionality in the MainForm. 
    /// If the match is uncertain, it prompts the user for confirmation. 
    /// The class supports a variety of commands, such as creating new workflows, opening files, saving, exiting, and adding tools to the workflow canvas, 
    /// by invoking methods on the main application form and providing spoken feedback through a TTS helper.
    /// </summary>
    public class CommandProcessor
    {
        private readonly MainForm mainForm;
        private Dictionary<string, string> commands;
        private readonly List<string> phrases;

        public CommandProcessor(MainForm form)
        {
            mainForm = form;
            commands = LoadCommandsFromXml();
            phrases = new List<string>(commands.Keys);
        }

        public void ProcessCommand(string command)
        {
            string commandKey = GetBestMatch(command.ToLower());
            Console.WriteLine("Command: " + command);
            ExecuteCommand(commandKey);
        }

        /// <summary>
        /// Loads command phrases and their associated keys from an XML file and returns them as a dictionary.
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> LoadCommandsFromXml()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "commands.xml");

            var doc = XDocument.Load(filePath);

            var commandMap = new Dictionary<string, string>();

            foreach (var command in doc.Descendants("command"))
            {
                var key = command.Attribute("key")?.Value.Trim().ToLowerInvariant();
                if (key == null) continue;

                foreach (var phrase in command.Elements("phrase"))
                {
                    var phraseText = phrase.Value.Trim().ToLowerInvariant();
                    if (!string.IsNullOrEmpty(phraseText))
                    {
                        commandMap[phraseText] = key;
                    }
                }
            }

            return commandMap;

        }

        /// <summary>
        /// Uses fuzzy string matching to find the closest command phrase to the user's input.
        /// If the best match score is above 80, returns the associated command key.
        /// Otherwise, prompts the user for confirmation before returning the command key or an empty string if declined.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private string GetBestMatch(string input)
        {
            var bestMatch = Process.ExtractOne(input.ToLowerInvariant(), phrases);

            if (bestMatch != null && bestMatch.Score > 80)
            {
                return commands[bestMatch.Value];
            }
            else
            {
                DialogResult result = MessageBox.Show($"Did you mean: {bestMatch?.Value}?", "Confirmation", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    return commands[bestMatch.Value];
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        /// <summary>
        /// Executes the specified command by matching the command key to a set of predefined actions.
        /// For each recognized command, it provides spoken feedback and invokes the corresponding method on the main form,
        /// such as creating a new workflow, opening or saving files, displaying dialogs, or adding tools to the workflow canvas.
        /// If the command key is not recognized, it notifies the user accordingly.
        /// </summary>
        /// <param name="commandKey">The key representing the command to execute.</param>
        private void ExecuteCommand(string commandKey)
        {
            switch (commandKey)
            {
                case "new_workflow":
                    TTSHelper.Speak("Creating a new workflow.");
                    //mainForm.Invoke(new Action(() => mainForm.AddNewWorkflowTab()));
                    mainForm.AddNewWorkflowTab();
                    break;
                case "open_file":
                    TTSHelper.Speak("Opening file.");
                    mainForm.OpenFile();
                    break;
                case "save_workflow":
                    TTSHelper.Speak("Saving this workflow.");
                    mainForm.SaveFile();
                    break;
                case "exit_application":
                    TTSHelper.Speak("Exiting application. Goodbye");
                    Application.Exit();
                    break;
                case "open_export":
                    TTSHelper.Speak("Opening export dialog.");
                    mainForm.ShowExportDialog();
                    break;
                case "open_manage":
                    mainForm.ShowManageDialog();
                    TTSHelper.Speak("Opening Manage dialog.");
                    break;
                case "open_report":
                    TTSHelper.Speak("Opening Report dialog.");
                    mainForm.ShowReportDialog();
                    break;
                case "open_settings":
                    TTSHelper.Speak("Opening Settings dialog.");
                    mainForm.ShowSettingsDialog();
                    break;
                case "open_about":
                    TTSHelper.Speak("Showing information about Alteryx.");
                    mainForm.ShowAboutDialog();
                    break;
                case "open_contact":
                    TTSHelper.Speak("Showing Contact details.");
                    mainForm.ShowContactDialog();
                    break;
                case "open_documentation":
                    TTSHelper.Speak("Opening documentation about Alteryx.");
                    mainForm.ShowDocumentationDialog();
                    break;
                case "add_calculator_tool":
                    TTSHelper.Speak("Adding a calculator tool to workflow.");
                    mainForm.AddToolToCanvas("Calculator");
                    break;
                case "add_button_tool":
                    TTSHelper.Speak("Adding a button tool to workflow.");
                    mainForm.AddToolToCanvas("Button");
                    //mainForm.Invoke(new Action(()=>mainForm.AddToolToCanvas("Button")));
                    break;
                case "add_text_box_tool":
                    TTSHelper.Speak("Adding a text box tool to workflow.");
                    mainForm.AddToolToCanvas("TextBox");
                    break;
                case "add_combo_box_tool":
                    TTSHelper.Speak("Adding a Combo box tool to workflow.");
                    mainForm.AddToolToCanvas("ComboBox");
                    break;
                case "close_dialog":
                    mainForm.CloseDialog();
                    //mainForm.Invoke(new Action(() => mainForm.CloseDialog()));
                    TTSHelper.Speak("Closing this dialog."); //to d0
                    break;
                case "close_workflow":
                    TTSHelper.Speak("Closing this dialog."); // to do
                    break;
                default:
                    TTSHelper.Speak("I could not recognize the command.");
                    break;
            }
        }
    }
}
