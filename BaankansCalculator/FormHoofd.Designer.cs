namespace BaankansCalculator
{
    partial class FormHoofd
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelToevoegen = new Panel();
            progressBarHoofd = new ProgressBar();
            textBoxTerminal = new TextBox();
            buttonDatabaseReset = new Button();
            buttonAddBeroep = new Button();
            buttonAddOpleiding = new Button();
            buttonAddNaam = new Button();
            textBoxBeroep = new TextBox();
            textBoxOpleiding = new TextBox();
            textBoxNaam = new TextBox();
            labelBeroep = new Label();
            labelOpleiding = new Label();
            labelNaam = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panelToevoegen.SuspendLayout();
            SuspendLayout();
            // 
            // panelToevoegen
            // 
            panelToevoegen.BorderStyle = BorderStyle.FixedSingle;
            panelToevoegen.Controls.Add(progressBarHoofd);
            panelToevoegen.Controls.Add(textBoxTerminal);
            panelToevoegen.Controls.Add(buttonDatabaseReset);
            panelToevoegen.Controls.Add(buttonAddBeroep);
            panelToevoegen.Controls.Add(buttonAddOpleiding);
            panelToevoegen.Controls.Add(buttonAddNaam);
            panelToevoegen.Controls.Add(textBoxBeroep);
            panelToevoegen.Controls.Add(textBoxOpleiding);
            panelToevoegen.Controls.Add(textBoxNaam);
            panelToevoegen.Controls.Add(labelBeroep);
            panelToevoegen.Controls.Add(labelOpleiding);
            panelToevoegen.Controls.Add(labelNaam);
            panelToevoegen.Dock = DockStyle.Left;
            panelToevoegen.Location = new Point(0, 0);
            panelToevoegen.Name = "panelToevoegen";
            panelToevoegen.Size = new Size(491, 894);
            panelToevoegen.TabIndex = 0;
            // 
            // progressBarHoofd
            // 
            progressBarHoofd.Dock = DockStyle.Bottom;
            progressBarHoofd.Location = new Point(0, 518);
            progressBarHoofd.Name = "progressBarHoofd";
            progressBarHoofd.Size = new Size(489, 53);
            progressBarHoofd.Style = ProgressBarStyle.Continuous;
            progressBarHoofd.TabIndex = 11;
            progressBarHoofd.Visible = false;
            // 
            // textBoxTerminal
            // 
            textBoxTerminal.BackColor = Color.Black;
            textBoxTerminal.BorderStyle = BorderStyle.None;
            textBoxTerminal.Dock = DockStyle.Bottom;
            textBoxTerminal.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxTerminal.ForeColor = Color.LimeGreen;
            textBoxTerminal.Location = new Point(0, 571);
            textBoxTerminal.Multiline = true;
            textBoxTerminal.Name = "textBoxTerminal";
            textBoxTerminal.ReadOnly = true;
            textBoxTerminal.ScrollBars = ScrollBars.Vertical;
            textBoxTerminal.Size = new Size(489, 321);
            textBoxTerminal.TabIndex = 10;
            // 
            // buttonDatabaseReset
            // 
            buttonDatabaseReset.Location = new Point(379, 78);
            buttonDatabaseReset.Name = "buttonDatabaseReset";
            buttonDatabaseReset.Size = new Size(107, 23);
            buttonDatabaseReset.TabIndex = 9;
            buttonDatabaseReset.Text = "Alles wissen";
            buttonDatabaseReset.UseVisualStyleBackColor = true;
            buttonDatabaseReset.Click += buttonDatabaseReset_Click;
            // 
            // buttonAddBeroep
            // 
            buttonAddBeroep.Location = new Point(224, 59);
            buttonAddBeroep.Name = "buttonAddBeroep";
            buttonAddBeroep.Size = new Size(75, 23);
            buttonAddBeroep.TabIndex = 8;
            buttonAddBeroep.Text = "Toevoegen";
            buttonAddBeroep.UseVisualStyleBackColor = true;
            buttonAddBeroep.Click += buttonAddBeroep_Click;
            buttonAddBeroep.KeyDown += textBoxBeroep_KeyDown;
            // 
            // buttonAddOpleiding
            // 
            buttonAddOpleiding.Location = new Point(224, 34);
            buttonAddOpleiding.Name = "buttonAddOpleiding";
            buttonAddOpleiding.Size = new Size(75, 23);
            buttonAddOpleiding.TabIndex = 7;
            buttonAddOpleiding.Text = "Toevoegen";
            buttonAddOpleiding.UseVisualStyleBackColor = true;
            buttonAddOpleiding.Click += buttonAddOpleiding_Click;
            buttonAddOpleiding.KeyDown += textBoxOpleiding_KeyDown;
            // 
            // buttonAddNaam
            // 
            buttonAddNaam.Location = new Point(224, 9);
            buttonAddNaam.Name = "buttonAddNaam";
            buttonAddNaam.Size = new Size(75, 23);
            buttonAddNaam.TabIndex = 6;
            buttonAddNaam.Text = "Toevoegen";
            buttonAddNaam.UseVisualStyleBackColor = true;
            buttonAddNaam.Click += buttonAddNaam_Click;
            buttonAddNaam.KeyDown += textBoxNaam_KeyDown;
            // 
            // textBoxBeroep
            // 
            textBoxBeroep.Location = new Point(84, 59);
            textBoxBeroep.Name = "textBoxBeroep";
            textBoxBeroep.Size = new Size(133, 23);
            textBoxBeroep.TabIndex = 5;
            textBoxBeroep.KeyDown += textBoxBeroep_KeyDown;
            // 
            // textBoxOpleiding
            // 
            textBoxOpleiding.Location = new Point(84, 34);
            textBoxOpleiding.Name = "textBoxOpleiding";
            textBoxOpleiding.Size = new Size(133, 23);
            textBoxOpleiding.TabIndex = 4;
            textBoxOpleiding.KeyDown += textBoxOpleiding_KeyDown;
            // 
            // textBoxNaam
            // 
            textBoxNaam.Location = new Point(84, 9);
            textBoxNaam.Name = "textBoxNaam";
            textBoxNaam.Size = new Size(133, 23);
            textBoxNaam.TabIndex = 3;
            textBoxNaam.KeyDown += textBoxNaam_KeyDown;
            // 
            // labelBeroep
            // 
            labelBeroep.AutoSize = true;
            labelBeroep.Location = new Point(14, 64);
            labelBeroep.Margin = new Padding(5);
            labelBeroep.Name = "labelBeroep";
            labelBeroep.Size = new Size(47, 15);
            labelBeroep.TabIndex = 2;
            labelBeroep.Text = "Beroep:";
            // 
            // labelOpleiding
            // 
            labelOpleiding.AutoSize = true;
            labelOpleiding.Location = new Point(14, 39);
            labelOpleiding.Margin = new Padding(5);
            labelOpleiding.Name = "labelOpleiding";
            labelOpleiding.Size = new Size(62, 15);
            labelOpleiding.TabIndex = 1;
            labelOpleiding.Text = "Opleiding:";
            // 
            // labelNaam
            // 
            labelNaam.AutoSize = true;
            labelNaam.Location = new Point(14, 14);
            labelNaam.Margin = new Padding(5);
            labelNaam.Name = "labelNaam";
            labelNaam.Size = new Size(42, 15);
            labelNaam.TabIndex = 0;
            labelNaam.Text = "Naam:";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Dock = DockStyle.Right;
            flowLayoutPanel1.Location = new Point(491, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(500, 894);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // FormHoofd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(984, 911);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panelToevoegen);
            MaximizeBox = false;
            MinimumSize = new Size(1000, 950);
            Name = "FormHoofd";
            Text = "Baanskans Calculator";
            panelToevoegen.ResumeLayout(false);
            panelToevoegen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelToevoegen;
        private Label labelBeroep;
        private Label labelOpleiding;
        private Label labelNaam;
        private Button buttonAddBeroep;
        private Button buttonAddOpleiding;
        private Button buttonAddNaam;
        private TextBox textBoxBeroep;
        private TextBox textBoxOpleiding;
        private TextBox textBoxNaam;
        private Button buttonDatabaseReset;
        private FlowLayoutPanel flowLayoutPanel1;
        private TextBox textBoxTerminal;
        private ProgressBar progressBarHoofd;
    }
}
