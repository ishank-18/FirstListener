using FirstListener.Controls;
using FirstListener.Dialogs;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using Pv;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace FirstListener
{
    public partial class MainForm : Form
    {
        private WakeWordListener wakeWordListener;
        private WhisperVoiceManager whisperManager;
        private MMDeviceEnumerator deviceEnumerator;
        private AudioDeviceNotificationClient deviceNotificationClient;
        private Form dialog;

        public MainForm()
        {
            InitializeComponent();
            InitializeToolPalette();

            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
        }

        #region Porcupine Integration

        /// <summary>
        /// Handles the form's Load event by initializing the wake word listener and voice manager,
        /// setting up the Porcupine engine with the provided access key, model, and keyword files,
        /// and registering for audio device change notifications to ensure robust wake word detection.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainForm_Load(object sender, EventArgs e)
        {
            string accessKey = "5voewiFO0hpP0iIhILkLmFZEc6nUNfmMtSmsauA3c5PqYcRhWjpoUQ=="; // Picovoice key
            string keywordPath =  @"Resources\Assets\Jarvis.ppn"; // Path to the Porcupine keyword file
            string modelPath = @"Resources\Assets\porcupine_params.pv"; // Path to the Porcupine model

            var commandProcessor = new CommandProcessor(this);
            whisperManager = new WhisperVoiceManager(commandProcessor, this);

            wakeWordListener = new WakeWordListener(accessKey, modelPath, keywordPath, async () =>
            {
                Console.WriteLine("[MainForm] Wake word callback triggered.");
                await InvokeAsync(async () =>
                {
                    Console.WriteLine("[MainForm] Inside InvokeAsync - calling OnWakeWordDetectedAsync");
                    //await Task.Run(() => whisperManager.OnWakeWordDetectedAsync());
                    await whisperManager.OnWakeWordDetectedAsync();
                });
            });

            wakeWordListener.Start();

            // Register for audio device change notifications
            deviceEnumerator = new MMDeviceEnumerator();
            deviceNotificationClient = new AudioDeviceNotificationClient(() =>
            {
                Console.WriteLine("[MainForm] Audio device changed. Restarting wake word listener...");
                wakeWordListener?.Restart();
            });
            
            deviceEnumerator.RegisterEndpointNotificationCallback(deviceNotificationClient);
        }

        private Task InvokeAsync(Func<Task> func)
        {
            var tcs = new TaskCompletionSource<bool>();

            Invoke(new Action(async () =>
            {
                try
                {
                    await func();
                    tcs.SetResult(true);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            }));

            return tcs.Task;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            wakeWordListener?.Dispose();
            deviceEnumerator?.UnregisterEndpointNotificationCallback(deviceNotificationClient);
            deviceEnumerator?.Dispose();
        }

        #endregion

        #region Tool functions

        private void InitializeToolPalette()
        {
            // Add sample tools to the palette
            foreach (var tool in Constants.ToolNames)
            {
                var label = new Label
                {
                    Text = tool,
                    AutoSize = true,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(5),
                    Cursor = Cursors.Hand
                };

                label.MouseDown += (s, e) =>
                {
                    label.DoDragDrop(label.Text, DragDropEffects.Copy);
                };

                toolPalettePanel.Controls.Add(label);
            }
        }

        private void canvasPanel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
                e.Effect = DragDropEffects.Copy;
        }

        private void canvasPanel_DragDrop(object sender, DragEventArgs e)
        {
            string toolName = (string)e.Data.GetData(DataFormats.Text);
            Control control = null;

            switch (toolName)
            {
                case "Calculator":
                    control = new CalculatorControl();
                    break;
                case "Button":
                    control = new ButtonControl();
                    break;
                case "TextBox":
                    control = new TextBoxControl();
                    break;
                case "ComboBox":
                    control = new ComboBoxControl();
                    break;
            }

            if (control != null && workflowTabControl.SelectedTab?.Controls[0] is FlowLayoutPanel canvas)
            {
                canvas.Controls.Add(control);
            }
        }

        #endregion

        #region Commands Implementation
        private void CreateNewWorkflowTab(string title = "Workflow")
        {
            var canvas = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AllowDrop = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            canvas.DragEnter += canvasPanel_DragEnter;
            canvas.DragDrop += canvasPanel_DragDrop;

            var tabPage = new TabPage(title + " " + (workflowTabControl.TabCount + 1));
            tabPage.Controls.Add(canvas);
            workflowTabControl.TabPages.Add(tabPage);
            workflowTabControl.SelectedTab = tabPage;
        }

        private void ShowDialog(string name)
        {
            dialog = null;

            switch (name)
            {
                case "Export":
                    dialog = new ExportForm();
                    break;
                case "Manage":
                    dialog = new ManageForm();
                    break;
                case "Report":
                    dialog = new ReportForm();
                    break;
                case "Settings":
                    dialog = new SettingsForm();
                    break;
            }

            dialog?.Show();
        }

        public void CloseDialog()
        {
            if (dialog != null && dialog.Visible)
            {
                dialog.Close();
                dialog = null;
            }
        }

        public void AddNewWorkflowTab()
        {
            TabPage newTab = new TabPage("Workflow " + (workflowTabControl.TabCount + 1));
            FlowLayoutPanel canvas = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            newTab.Controls.Add(canvas);
            workflowTabControl.TabPages.Add(newTab);
            workflowTabControl.SelectedTab = newTab;
        }

        public void OpenFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Load workflow logic here
                    MessageBox.Show("Opened: " + ofd.FileName);
                }
            }
        }

        public void SaveFile()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Save workflow logic here
                    MessageBox.Show("Saved to: " + sfd.FileName);
                }
            }
        }

        public void ShowExportDialog()
        {
            new ExportForm().ShowDialog();
        }

        public void ShowManageDialog()
        {
            new ManageForm().ShowDialog();
        }

        public void ShowReportDialog()
        {
            new ReportForm().ShowDialog();
        }

        public void ShowSettingsDialog()
        {
            new SettingsForm().ShowDialog();
        }

        public void ShowAboutDialog()
        {
            MessageBox.Show("About this app...");
        }

        public void ShowContactDialog()
        {
            MessageBox.Show("Contact us at...");
        }

        public void ShowDocumentationDialog()
        {
            MessageBox.Show("Documentation goes here...");
        }

        public void AddToolToCanvas(string toolName)
        {
            if (workflowTabControl.SelectedTab == null) return;

            FlowLayoutPanel canvas = workflowTabControl.SelectedTab.Controls
            .OfType<FlowLayoutPanel>().FirstOrDefault();

            if (canvas == null) return;

            Control newControl = null;

            switch (toolName.ToLower())
            {
                case "calculator":
                    newControl = new CalculatorControl();
                    break;
                case "button":
                    newControl = new ButtonControl();
                    break;
                case "textbox":
                    newControl = new TextBoxControl();
                    break;
                case "combobox":
                    newControl = new ComboBoxControl();
                    break;
            }

            if (newControl != null)
            {
                newControl.Margin = new Padding(5);
                canvas.Controls.Add(newControl);
            }
        }

        #endregion
    }
}