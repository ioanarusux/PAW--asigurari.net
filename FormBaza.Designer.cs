namespace REST_1059_RUSU_ANA_IOANA
{
    partial class FormBaza
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.cmbAsigurari = new System.Windows.Forms.ComboBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.vizualizareClientiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.graficeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.graficAsigurariToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.lblAsig = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(100, 127);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Alege tipul de asigurare:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(216, 229);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(137, 52);
            this.button1.TabIndex = 1;
            this.button1.Text = "Aplica acum!";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmbAsigurari
            // 
            this.cmbAsigurari.FormattingEnabled = true;
            this.cmbAsigurari.Location = new System.Drawing.Point(296, 128);
            this.cmbAsigurari.Margin = new System.Windows.Forms.Padding(2);
            this.cmbAsigurari.Name = "cmbAsigurari";
            this.cmbAsigurari.Size = new System.Drawing.Size(192, 21);
            this.cmbAsigurari.TabIndex = 2;
            this.cmbAsigurari.SelectedIndexChanged += new System.EventHandler(this.cmbAsigurari_SelectedIndexChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // vizualizareClientiToolStripMenuItem
            // 
            this.vizualizareClientiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.graficeToolStripMenuItem,
            this.printToolStripMenuItem});
            this.vizualizareClientiToolStripMenuItem.Name = "vizualizareClientiToolStripMenuItem";
            this.vizualizareClientiToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.vizualizareClientiToolStripMenuItem.Text = "Baza de date";
            this.vizualizareClientiToolStripMenuItem.Click += new System.EventHandler(this.vizualizareClientiToolStripMenuItem_Click);
            // 
            // graficeToolStripMenuItem
            // 
            this.graficeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.graficAsigurariToolStripMenuItem});
            this.graficeToolStripMenuItem.Name = "graficeToolStripMenuItem";
            this.graficeToolStripMenuItem.Size = new System.Drawing.Size(111, 22);
            this.graficeToolStripMenuItem.Text = "Grafice";
            // 
            // graficAsigurariToolStripMenuItem
            // 
            this.graficAsigurariToolStripMenuItem.Name = "graficAsigurariToolStripMenuItem";
            this.graficAsigurariToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.graficAsigurariToolStripMenuItem.Text = "Grafic Asigurari";
            // 
            // printToolStripMenuItem
            // 
            this.printToolStripMenuItem.Name = "printToolStripMenuItem";
            this.printToolStripMenuItem.Size = new System.Drawing.Size(111, 22);
            this.printToolStripMenuItem.Text = "print";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.vizualizareClientiToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(600, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // lblAsig
            // 
            this.lblAsig.AutoSize = true;
            this.lblAsig.Location = new System.Drawing.Point(226, 177);
            this.lblAsig.Name = "lblAsig";
            this.lblAsig.Size = new System.Drawing.Size(35, 13);
            this.lblAsig.TabIndex = 6;
            this.lblAsig.Text = "label2";
            // 
            // FormBaza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.lblAsig);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.cmbAsigurari);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "FormBaza";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Companie Asigurari";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmbAsigurari;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem vizualizareClientiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem graficeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem graficAsigurariToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Label lblAsig;
    }
}

