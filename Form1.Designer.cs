namespace HangmanGame1
{
    partial class Form1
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
            this.groupBoxCrtez = new System.Windows.Forms.GroupBox();
            this.panel_za_crtez = new System.Windows.Forms.Panel();
            this.groupBoxLabels = new System.Windows.Forms.GroupBox();
            this.scoreLabel = new System.Windows.Forms.Label();
            this.slovaLabel = new System.Windows.Forms.Label();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.BrSlovaLabel = new System.Windows.Forms.Label();
            this.groupBoxButtons = new System.Windows.Forms.GroupBox();
            this.textBoxRijec = new System.Windows.Forms.TextBox();
            this.textBoxSlova = new System.Windows.Forms.TextBox();
            this.unesi_rijec_button = new System.Windows.Forms.Button();
            this.unesi_slovo_button = new System.Windows.Forms.Button();
            this.groupBoxCrtez.SuspendLayout();
            this.groupBoxLabels.SuspendLayout();
            this.groupBoxButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxCrtez
            // 
            this.groupBoxCrtez.Controls.Add(this.panel_za_crtez);
            this.groupBoxCrtez.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCrtez.Name = "groupBoxCrtez";
            this.groupBoxCrtez.Size = new System.Drawing.Size(446, 571);
            this.groupBoxCrtez.TabIndex = 0;
            this.groupBoxCrtez.TabStop = false;
            // 
            // panel_za_crtez
            // 
            this.panel_za_crtez.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_za_crtez.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_za_crtez.Location = new System.Drawing.Point(3, 23);
            this.panel_za_crtez.Name = "panel_za_crtez";
            this.panel_za_crtez.Size = new System.Drawing.Size(440, 545);
            this.panel_za_crtez.TabIndex = 0;
            // 
            // groupBoxLabels
            // 
            this.groupBoxLabels.Controls.Add(this.scoreLabel);
            this.groupBoxLabels.Controls.Add(this.slovaLabel);
            this.groupBoxLabels.Controls.Add(this.categoryLabel);
            this.groupBoxLabels.Controls.Add(this.BrSlovaLabel);
            this.groupBoxLabels.Location = new System.Drawing.Point(475, 12);
            this.groupBoxLabels.Name = "groupBoxLabels";
            this.groupBoxLabels.Size = new System.Drawing.Size(603, 336);
            this.groupBoxLabels.TabIndex = 1;
            this.groupBoxLabels.TabStop = false;
            // 
            // scoreLabel
            // 
            this.scoreLabel.AutoSize = true;
            this.scoreLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            this.scoreLabel.Location = new System.Drawing.Point(462, 23);
            this.scoreLabel.Name = "scoreLabel";
            this.scoreLabel.Size = new System.Drawing.Size(63, 28);
            this.scoreLabel.TabIndex = 3;
            this.scoreLabel.Text = "Score:";
            // 
            // slovaLabel
            // 
            this.slovaLabel.AutoSize = true;
            this.slovaLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.slovaLabel.Location = new System.Drawing.Point(260, 295);
            this.slovaLabel.Name = "slovaLabel";
            this.slovaLabel.Size = new System.Drawing.Size(168, 28);
            this.slovaLabel.TabIndex = 2;
            this.slovaLabel.Text = "Iskoristena slova:";
            // 
            // categoryLabel
            // 
            this.categoryLabel.AutoSize = true;
            this.categoryLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.categoryLabel.Location = new System.Drawing.Point(6, 23);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(108, 28);
            this.categoryLabel.TabIndex = 1;
            this.categoryLabel.Text = "Kategorija:";
            // 
            // BrSlovaLabel
            // 
            this.BrSlovaLabel.AutoSize = true;
            this.BrSlovaLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.BrSlovaLabel.Location = new System.Drawing.Point(21, 295);
            this.BrSlovaLabel.Name = "BrSlovaLabel";
            this.BrSlovaLabel.Size = new System.Drawing.Size(105, 28);
            this.BrSlovaLabel.TabIndex = 0;
            this.BrSlovaLabel.Text = "Broj slova:";
            // 
            // groupBoxButtons
            // 
            this.groupBoxButtons.Controls.Add(this.textBoxRijec);
            this.groupBoxButtons.Controls.Add(this.textBoxSlova);
            this.groupBoxButtons.Controls.Add(this.unesi_rijec_button);
            this.groupBoxButtons.Controls.Add(this.unesi_slovo_button);
            this.groupBoxButtons.Location = new System.Drawing.Point(475, 354);
            this.groupBoxButtons.Name = "groupBoxButtons";
            this.groupBoxButtons.Size = new System.Drawing.Size(603, 226);
            this.groupBoxButtons.TabIndex = 2;
            this.groupBoxButtons.TabStop = false;
            // 
            // textBoxRijec
            // 
            this.textBoxRijec.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxRijec.Location = new System.Drawing.Point(398, 112);
            this.textBoxRijec.Name = "textBoxRijec";
            this.textBoxRijec.Size = new System.Drawing.Size(178, 34);
            this.textBoxRijec.TabIndex = 3;
            // 
            // textBoxSlova
            // 
            this.textBoxSlova.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxSlova.Location = new System.Drawing.Point(168, 112);
            this.textBoxSlova.MaxLength = 1;
            this.textBoxSlova.Name = "textBoxSlova";
            this.textBoxSlova.Size = new System.Drawing.Size(34, 34);
            this.textBoxSlova.TabIndex = 2;
            // 
            // unesi_rijec_button
            // 
            this.unesi_rijec_button.BackColor = System.Drawing.SystemColors.Control;
            this.unesi_rijec_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.unesi_rijec_button.Location = new System.Drawing.Point(260, 97);
            this.unesi_rijec_button.Name = "unesi_rijec_button";
            this.unesi_rijec_button.Size = new System.Drawing.Size(132, 65);
            this.unesi_rijec_button.TabIndex = 1;
            this.unesi_rijec_button.Text = "Unesi rijec";
            this.unesi_rijec_button.UseVisualStyleBackColor = false;
            this.unesi_rijec_button.Click += new System.EventHandler(this.unesi_rijec_button_Click);
            // 
            // unesi_slovo_button
            // 
            this.unesi_slovo_button.BackColor = System.Drawing.SystemColors.Control;
            this.unesi_slovo_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.unesi_slovo_button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.unesi_slovo_button.Location = new System.Drawing.Point(21, 97);
            this.unesi_slovo_button.Name = "unesi_slovo_button";
            this.unesi_slovo_button.Size = new System.Drawing.Size(141, 65);
            this.unesi_slovo_button.TabIndex = 0;
            this.unesi_slovo_button.Text = "Unesi slovo";
            this.unesi_slovo_button.UseVisualStyleBackColor = false;
            this.unesi_slovo_button.Click += new System.EventHandler(this.unesi_slovo_button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1090, 595);
            this.Controls.Add(this.groupBoxButtons);
            this.Controls.Add(this.groupBoxLabels);
            this.Controls.Add(this.groupBoxCrtez);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.Text = "My App";
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.groupBoxCrtez.ResumeLayout(false);
            this.groupBoxLabels.ResumeLayout(false);
            this.groupBoxLabels.PerformLayout();
            this.groupBoxButtons.ResumeLayout(false);
            this.groupBoxButtons.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox groupBoxCrtez;
        private Panel panel_za_crtez;
        private GroupBox groupBoxLabels;
        private Label BrSlovaLabel;
        private GroupBox groupBoxButtons;
        private TextBox textBoxRijec;
        private TextBox textBoxSlova;
        private Button unesi_rijec_button;
        private Button unesi_slovo_button;
        private Label categoryLabel;
        private Label slovaLabel;
        private Label scoreLabel;
    }
}