using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Speech.Recognition;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlteryxListener
{
    public class WindowsVoiceManager
    {
        private SpeechRecognitionEngine wakeWordRecognizer;
        private SpeechRecognitionEngine commandRecognizer;
        private Timer timeoutTimer;
        private bool isListening;
        public event Action<string> CommandRecognized;
        public event Action ListeningStarted;
        public event Action ListeningEnded;

        public WindowsVoiceManager()
        {
            InitializeRecognizers();
            InitializeTimer();
        }

        private void InitializeRecognizers()
        {
            wakeWordRecognizer = new SpeechRecognitionEngine(new CultureInfo("en-US"));
            commandRecognizer = new SpeechRecognitionEngine(new CultureInfo("en-US"));

            wakeWordRecognizer.LoadGrammar(new Grammar(new GrammarBuilder(Constants.WakeWord)));

            //Choices commandChoices = new Choices();
            //commandChoices.Add(Constants.KnownCommands.ToArray());
            //commandRecognizer.LoadGrammar(new Grammar(new GrammarBuilder(commandChoices)));

            //commandRecognizer.LoadGrammar(new DictationGrammar());

            string grammarPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Resources\grammar.xml");

            Grammar srgsGrammar = new Grammar(grammarPath);
            commandRecognizer.LoadGrammar(srgsGrammar);

            wakeWordRecognizer.SpeechRecognized += (s, e) =>
            {
                if (e.Result.Text.ToLower().Contains(Constants.WakeWord))
                {
                    StartListening();
                }
            };

            commandRecognizer.SpeechRecognized += (s, e) =>
            {
                if (isListening)
                {
                    Console.WriteLine("Recognized: " + e.Result.Text);

                    timeoutTimer.Stop();
                    StopListening();
                    CommandRecognized?.Invoke(e.Result.Text);                    
                }
            };

            commandRecognizer.SpeechDetected += (s, e) =>
            {
                if (isListening)
                {
                    timeoutTimer.Stop();
                    timeoutTimer.Start();
                }
            };
        }

        private void InitializeTimer()
        {
            timeoutTimer = new Timer { Interval = 10000 };
            timeoutTimer.Tick += (s, e) => StopListening();
        }

        public void Start()
        {
            wakeWordRecognizer.SetInputToDefaultAudioDevice();
            wakeWordRecognizer.RecognizeAsync(RecognizeMode.Multiple);

            commandRecognizer.SetInputToDefaultAudioDevice();
        }

        private void StartListening()
        {
            if (isListening) return; // Prevent re-entry

            isListening = true;
            ListeningStarted?.Invoke();
            timeoutTimer.Start();

            try
            {
                if (commandRecognizer.AudioState != AudioState.Speech)
                {
                    commandRecognizer.RecognizeAsync(RecognizeMode.Multiple);
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Recognizer already running: " + ex.Message);
            }
        }

        private void StopListening()
        {
            if (!isListening) return;

            isListening = false;
            timeoutTimer.Stop();

            try
            {
                if (commandRecognizer != null)
                {
                    commandRecognizer.RecognizeAsyncCancel();
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Error stopping recognizer: " + ex.Message);
            }

            ListeningEnded?.Invoke();
        }
    }
}
