namespace REST_1059_RUSU_ANA_IOANA
{
    partial class FormSumar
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblSumarClient = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblSumarAsigurare = new System.Windows.Forms.Label();
            this.cmbPerioada = new System.Windows.Forms.ComboBox();
            this.dtpDataStart = new System.Windows.Forms.DateTimePicker();
            this.lblTotalPlata = new System.Windows.Forms.Label();
            this.btnEmitePolita = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnPagPrincipala = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblSumarClient);
            this.groupBox1.Location = new System.Drawing.Point(9, 10);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(284, 81);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sumar Date Client";
            // 
            // lblSumarClient
            // 
            this.lblSumarClient.AutoSize = true;
            this.lblSumarClient.Location = new System.Drawing.Point(4, 16);
            this.lblSumarClient.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSumarClient.Name = "lblSumarClient";
            this.lblSumarClient.Size = new System.Drawing.Size(32, 13);
            this.lblSumarClient.TabIndex = 2;
            this.lblSumarClient.Text = "client";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblSumarAsigurare);
            this.groupBox2.Location = new System.Drawing.Point(9, 119);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(284, 81);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Sumar Tip Asigurare";
            // 
            // lblSumarAsigurare
            // 
            this.lblSumarAsigurare.AutoSize = true;
            this.lblSumarAsigurare.Location = new System.Drawing.Point(4, 16);
            this.lblSumarAsigurare.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSumarAsigurare.Name = "lblSumarAsigurare";
            this.lblSumarAsigurare.Size = new System.Drawing.Size(50, 13);
            this.lblSumarAsigurare.TabIndex = 3;
            this.lblSumarAsigurare.Text = "asigurare";
            // 
            // cmbPerioada
            // 
            this.cmbPerioada.FormattingEnabled = true;
            this.cmbPerioada.Location = new System.Drawing.Point(475, 72);
            this.cmbPerioada.Margin = new System.Windows.Forms.Padding(2);
            this.cmbPerioada.Name = "cmbPerioada";
            this.cmbPerioada.Size = new System.Drawing.Size(92, 21);
            this.cmbPerioada.TabIndex = 4;
            this.cmbPerioada.SelectedIndexChanged += new System.EventHandler(this.cmbPerioada_SelectedIndexChanged);
            // 
            // dtpDataStart
            // 
            this.dtpDataStart.Location = new System.Drawing.Point(416, 22);
            this.dtpDataStart.Margin = new System.Windows.Forms.Padding(2);
            this.dtpDataStart.Name = "dtpDataStart";
            this.dtpDataStart.Size = new System.Drawing.Size(151, 20);
            this.dtpDataStart.TabIndex = 5;
            // 
            // lblTotalPlata
            // 
            this.lblTotalPlata.AutoSize = true;
            this.lblTotalPlata.Location = new System.Drawing.Point(472, 119);
            this.lblTotalPlata.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalPlata.Name = "lblTotalPlata";
            this.lblTotalPlata.Size = new System.Drawing.Size(27, 13);
            this.lblTotalPlata.TabIndex = 6;
            this.lblTotalPlata.Text = "total";
            // 
            // btnEmitePolita
            // 
            this.btnEmitePolita.Location = new System.Drawing.Point(393, 156);
            this.btnEmitePolita.Margin = new System.Windows.Forms.Padding(2);
            this.btnEmitePolita.Name = "btnEmitePolita";
            this.btnEmitePolita.Size = new System.Drawing.Size(104, 45);
            this.btnEmitePolita.TabIndex = 7;
            this.btnEmitePolita.Text = "Emite Polita";
            this.btnEmitePolita.UseVisualStyleBackColor = true;
            this.btnEmitePolita.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(333, 74);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Alege Periada de Valabilitate";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(333, 27);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Data start:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(333, 119);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Total de plata:";
            // 
            // btnPagPrincipala
            // 
            this.btnPagPrincipala.Location = new System.Drawing.Point(393, 207);
            this.btnPagPrincipala.Name = "btnPagPrincipala";
            this.btnPagPrincipala.Size = new System.Drawing.Size(104, 42);
            this.btnPagPrincipala.TabIndex = 11;
            this.btnPagPrincipala.Text = "Inapoi la prima pagina";
            this.btnPagPrincipala.UseVisualStyleBackColor = true;
            this.btnPagPrincipala.Click += new System.EventHandler(this.btnPagPrincipala_Click);
            // 
            // FormSumar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.btnPagPrincipala);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnEmitePolita);
            this.Controls.Add(this.lblTotalPlata);
            this.Controls.Add(this.dtpDataStart);
            this.Controls.Add(this.cmbPerioada);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormSumar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sumar";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.Label lblSumarClient;
        private System.Windows.Forms.Label lblSumarAsigurare;
        private System.Windows.Forms.ComboBox cmbPerioada;
        private System.Windows.Forms.DateTimePicker dtpDataStart;
        private System.Windows.Forms.Label lblTotalPlata;
        private System.Windows.Forms.Button btnEmitePolita;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnPagPrincipala;
    }
}