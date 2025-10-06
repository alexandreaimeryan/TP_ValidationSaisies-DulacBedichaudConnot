namespace TP_ValidationSaisies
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
            tbx_Nom = new TextBox();
            lbl_Nom = new Label();
            lbl_Age = new Label();
            lbl_Departement = new Label();
            lbl_Date = new Label();
            tbx_Age = new TextBox();
            tbx_Departement = new TextBox();
            tbx_Date = new TextBox();
            btn_VerifierFormulaire = new Button();
            SuspendLayout();
            // 
            // tbx_Nom
            // 
            tbx_Nom.Location = new Point(217, 66);
            tbx_Nom.Name = "tbx_Nom";
            tbx_Nom.Size = new Size(100, 23);
            tbx_Nom.TabIndex = 0;
            tbx_Nom.TextChanged += textBox1_TextChanged;
            // 
            // lbl_Nom
            // 
            lbl_Nom.AutoSize = true;
            lbl_Nom.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Nom.Location = new Point(110, 72);
            lbl_Nom.Name = "lbl_Nom";
            lbl_Nom.Size = new Size(34, 15);
            lbl_Nom.TabIndex = 1;
            lbl_Nom.Text = "Nom";
            // 
            // lbl_Age
            // 
            lbl_Age.AutoSize = true;
            lbl_Age.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Age.Location = new Point(106, 109);
            lbl_Age.Name = "lbl_Age";
            lbl_Age.Size = new Size(29, 15);
            lbl_Age.TabIndex = 2;
            lbl_Age.Text = "Age";
            lbl_Age.Click += label1_Click;
            // 
            // lbl_Departement
            // 
            lbl_Departement.AutoSize = true;
            lbl_Departement.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Departement.Location = new Point(106, 143);
            lbl_Departement.Name = "lbl_Departement";
            lbl_Departement.Size = new Size(83, 15);
            lbl_Departement.TabIndex = 3;
            lbl_Departement.Text = "Departement";
            // 
            // lbl_Date
            // 
            lbl_Date.AutoSize = true;
            lbl_Date.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Date.Location = new Point(106, 179);
            lbl_Date.Name = "lbl_Date";
            lbl_Date.Size = new Size(34, 15);
            lbl_Date.TabIndex = 4;
            lbl_Date.Text = "Date";
            // 
            // tbx_Age
            // 
            tbx_Age.Location = new Point(217, 106);
            tbx_Age.Name = "tbx_Age";
            tbx_Age.Size = new Size(100, 23);
            tbx_Age.TabIndex = 5;
            // 
            // tbx_Departement
            // 
            tbx_Departement.Location = new Point(217, 143);
            tbx_Departement.Name = "tbx_Departement";
            tbx_Departement.Size = new Size(100, 23);
            tbx_Departement.TabIndex = 6;
            // 
            // tbx_Date
            // 
            tbx_Date.Location = new Point(217, 179);
            tbx_Date.Name = "tbx_Date";
            tbx_Date.Size = new Size(100, 23);
            tbx_Date.TabIndex = 7;
            // 
            // btn_VerifierFormulaire
            // 
            btn_VerifierFormulaire.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_VerifierFormulaire.Location = new Point(106, 293);
            btn_VerifierFormulaire.Name = "btn_VerifierFormulaire";
            btn_VerifierFormulaire.Size = new Size(75, 23);
            btn_VerifierFormulaire.TabIndex = 8;
            btn_VerifierFormulaire.Text = "Vérifier";
            btn_VerifierFormulaire.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_VerifierFormulaire);
            Controls.Add(tbx_Date);
            Controls.Add(tbx_Departement);
            Controls.Add(tbx_Age);
            Controls.Add(lbl_Date);
            Controls.Add(lbl_Departement);
            Controls.Add(lbl_Age);
            Controls.Add(lbl_Nom);
            Controls.Add(tbx_Nom);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbx_Nom;
        private Label lbl_Nom;
        private Label lbl_Age;
        private Label lbl_Departement;
        private Label lbl_Date;
        private TextBox tbx_Age;
        private TextBox tbx_Departement;
        private TextBox tbx_Date;
        private Button btn_VerifierFormulaire;
    }
}
