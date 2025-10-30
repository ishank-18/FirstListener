using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;

namespace FirstListener
{
    /// <summary>
    /// Provides static helper methods for text-to-speech functionality using the
    /// System.Speech.Synthesis.SpeechSynthesizer class. Allows asynchronous speaking
    /// of text strings within the FirstListener namespace.
    /// </summary>
    public static class TTSHelper
    {
        private static readonly SpeechSynthesizer synthesizer = new SpeechSynthesizer();

        public static void Speak(string text)
        {
            synthesizer.SpeakAsync(text); //todo
        }
    }
}
