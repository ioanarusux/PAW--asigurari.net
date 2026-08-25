namespace REST_1059_RUSU_ANA_IOANA
{
    partial class FormBD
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
            this.lstClienti = new System.Windows.Forms.ListView();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnInapoi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstClienti
            // 
            this.lstClienti.HideSelection = false;
            this.lstClienti.Location = new System.Drawing.Point(12, 12);
            this.lstClienti.Name = "lstClienti";
            this.lstClienti.Size = new System.Drawing.Size(574, 299);
            this.lstClienti.TabIndex = 0;
            this.lstClienti.UseCompatibleStateImageBehavior = false;
            this.lstClienti.View = System.Windows.Forms.View.Details;
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(12, 317);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 37);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Editeaza";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(94, 318);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(75, 36);
            this.btnSterge.TabIndex = 2;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnInapoi
            // 
            this.btnInapoi.Location = new System.Drawing.Point(511, 317);
            this.btnInapoi.Name = "btnInapoi";
            this.btnInapoi.Size = new System.Drawing.Size(75, 37);
            this.btnInapoi.TabIndex = 3;
            this.btnInapoi.Text = "Inapoi";
            this.btnInapoi.UseVisualStyleBackColor = true;
            this.btnInapoi.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // FormBD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(598, 366);
            this.Controls.Add(this.btnInapoi);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.lstClienti);
            this.Name = "FormBD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Baza de date";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lstClienti;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnInapoi;
    }
}