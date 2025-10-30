using System.Windows.Forms;

namespace FirstListener
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private FlowLayoutPanel toolPalettePanel;        
        private MenuStrip menuStrip;
        private TabControl workflowTabControl;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.toolPalettePanel = new FlowLayoutPanel();

            // workflowTabControl
            this.workflowTabControl = new System.Windows.Forms.TabControl();
            this.workflowTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Controls.Add(this.workflowTabControl);

            
            // 
            // toolPalettePanel
            // 
            this.toolPalettePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.toolPalettePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.toolPalettePanel.Width = 150;
            this.toolPalettePanel.FlowDirection = FlowDirection.TopDown;
            this.toolPalettePanel.WrapContents = false;
            this.toolPalettePanel.AutoScroll = true;
            this.toolPalettePanel.Padding = new Padding(10);

            // 
            // canvasPanel
            // 
            //this.canvasPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //this.canvasPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            //this.canvasPanel.AllowDrop = true;
            //this.canvasPanel.DragEnter += new System.Windows.Forms.DragEventHandler(this.canvasPanel_DragEnter);
            //this.canvasPanel.DragDrop += new System.Windows.Forms.DragEventHandler(this.canvasPanel_DragDrop);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 500);
            //this.Controls.Add(this.canvasPanel);
            this.Controls.Add(this.toolPalettePanel);
            this.Name = "MainForm";
            this.Text = "Workflow Builder";

            menuStrip = new MenuStrip();


            // File Menu
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("New", null, (s, e) => CreateNewWorkflowTab());
            fileMenu.DropDownItems.Add("Open", null, (s, e) => MessageBox.Show("Open clicked"));
            fileMenu.DropDownItems.Add("Save", null, (s, e) => MessageBox.Show("Save clicked"));
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => this.Close());

            // Options Menu
            ToolStripMenuItem optionsMenu = new ToolStripMenuItem("Options");
            optionsMenu.DropDownItems.Add("Export", null, (s, e) => ShowDialog("Export"));
            optionsMenu.DropDownItems.Add("Manage", null, (s, e) => ShowDialog("Manage"));
            optionsMenu.DropDownItems.Add("Report", null, (s, e) => ShowDialog("Report"));
            optionsMenu.DropDownItems.Add("Settings", null, (s, e) => ShowDialog("Settings"));

            // Help Menu
            ToolStripMenuItem helpMenu = new ToolStripMenuItem("Help");
            helpMenu.DropDownItems.Add("About", null, (s, e) => MessageBox.Show("Workflow Builder v1.0"));
            helpMenu.DropDownItems.Add("Contact", null, (s, e) => MessageBox.Show("Contact us at support@example.com"));
            helpMenu.DropDownItems.Add("Documentation", null, (s, e) => MessageBox.Show("Documentation coming soon!"));

            // Add menus to MenuStrip
            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(optionsMenu);
            menuStrip.Items.Add(helpMenu);

            // Add MenuStrip to the form
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);


            this.ResumeLayout(false);

            //this.Load += Form1_Load;
        }

        #endregion
    }
}

