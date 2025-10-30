using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Recognition;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlteryxListener
{
    public class SpeechRecognizer
    {
        private SpeechRecognitionEngine recognizer;
        private MainForm mainForm;
        private Grammar wakeWordGrammar;
        private Grammar commandGrammar;


        public SpeechRecognizer(MainForm form)
        {
            mainForm = form;
            InitializeRecognizer();
        }

        private void InitializeRecognizer()
        {
            recognizer = new SpeechRecognitionEngine();
            recognizer.SetInputToDefaultAudioDevice();

            Choices wakeWord = new Choices("hey Alteryx");

            GrammarBuilder wakeBuilder = new GrammarBuilder(wakeWord);
            wakeWordGrammar = new Grammar(wakeBuilder) { Name = "WakeWord" };

            // Define voice commands
            Choices commands = new Choices(new string[]
     {
 "new workflow", "open file", "save workflow", "exit application",
 "open export", "open manage", "open report", "open settings",
 "open about", "open contact", "open documentation",
 "add calculator tool", "add button tool", "add text box tool", "add combo box tool"
     });


            GrammarBuilder commandBuilder = new GrammarBuilder(commands);
            commandGrammar = new Grammar(commandBuilder) { Name = "Commands" };

            recognizer.LoadGrammar(wakeWordGrammar);

            recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
            recognizer.RecognizeAsync(RecognizeMode.Multiple);
        }

        private bool isListeningForCommands = false;
        private Timer commandTimeoutTimer;

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string text = e.Result.Text.ToLower();

            if (!isListeningForCommands)
            {
                if (text == "hey alteryx")
                {
                    mainForm.Cursor = Cursors.WaitCursor;
                    Application.DoEvents();

                    isListeningForCommands = true;
                    recognizer.UnloadAllGrammars();
                    recognizer.LoadGrammar(commandGrammar);


                    // Start timeout timer (e.g., 10 seconds)
                    if (commandTimeoutTimer == null)
                    {
                        commandTimeoutTimer = new Timer();
                        commandTimeoutTimer.Interval = 15000;
                        commandTimeoutTimer.Tick += CommandTimeoutTimer_Tick;
                        commandTimeoutTimer.Start();
                    }

                    commandTimeoutTimer.Stop();
                    commandTimeoutTimer.Start();

                }
            }
            else
            {
                commandTimeoutTimer?.Stop();
                ExecuteCommand(text);
                mainForm.Cursor = Cursors.Default;
                ResetToWakeWordMode();
            }
        }

        private void CommandTimeoutTimer_Tick(object sender, EventArgs e)
        {
            commandTimeoutTimer.Stop();
            isListeningForCommands = false;
            mainForm.Cursor = Cursors.Default;

        }

        private void ResetToWakeWordMode()
        {
            isListeningForCommands = false;
            recognizer.UnloadAllGrammars();
            recognizer.LoadGrammar(wakeWordGrammar);
            //mainForm.HideListeningIndicator();
        }

        private void ExecuteCommand(string command)
        {
            switch (command)
            {
                case "new workflow":
                    mainForm.AddNewWorkflowTab();
                    break;
                case "open file":
                    mainForm.OpenFile();
                    break;
                case "save workflow":
                    mainForm.SaveFile();
                    break;
                case "exit application":
                    System.Windows.Forms.Application.Exit();
                    break;
                case "open export":
                    mainForm.ShowExportDialog();
                    break;
                case "open manage":
                    mainForm.ShowManageDialog();
                    break;
                case "open report":
                    mainForm.ShowReportDialog();
                    break;
                case "open settings":
                    mainForm.ShowSettingsDialog();
                    break;
                case "open about":
                    mainForm.ShowAboutDialog();
                    break;
                case "open contact":
                    mainForm.ShowContactDialog();
                    break;
                case "open documentation":
                    mainForm.ShowDocumentationDialog();
                    break;
                case "add calculator tool":
                    mainForm.AddToolToCanvas("Calculator");
                    break;
                case "add button tool":
                    mainForm.AddToolToCanvas("Button");
                    break;
                case "add text box tool":
                    mainForm.AddToolToCanvas("TextBox");
                    break;
                case "add combo box tool":
                    mainForm.AddToolToCanvas("ComboBox");
                    break;
            }
        }
    }
}
