namespace Inventario
{
    partial class Form2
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
            BtnAsis = new Button();
            BtnAr = new Button();
            btnZona = new Button();
            BtnAE = new Button();
            BtnEv = new Button();
            BtnAF = new Button();
            BtnTotal = new Button();
            BtnCasos = new Button();
            SuspendLayout();
            // 
            // BtnAsis
            // 
            BtnAsis.Location = new Point(27, 12);
            BtnAsis.Name = "BtnAsis";
            BtnAsis.Size = new Size(75, 23);
            BtnAsis.TabIndex = 0;
            BtnAsis.Text = "Asistencia";
            BtnAsis.UseVisualStyleBackColor = true;
            BtnAsis.Click += BtnAsis_Click;
            // 
            // BtnAr
            // 
            BtnAr.Location = new Point(138, 12);
            BtnAr.Name = "BtnAr";
            BtnAr.Size = new Size(75, 23);
            BtnAr.TabIndex = 1;
            BtnAr.Text = "Alumnos Retirados";
            BtnAr.UseVisualStyleBackColor = true;
            BtnAr.Click += BtnAr_Click;
            // 
            // btnZona
            // 
            btnZona.Location = new Point(27, 52);
            btnZona.Name = "btnZona";
            btnZona.Size = new Size(75, 23);
            btnZona.TabIndex = 2;
            btnZona.Text = "zona";
            btnZona.UseVisualStyleBackColor = true;
            btnZona.Click += btnZona_Click;
            // 
            // BtnAE
            // 
            BtnAE.Location = new Point(148, 52);
            BtnAE.Name = "BtnAE";
            BtnAE.Size = new Size(75, 23);
            BtnAE.TabIndex = 3;
            BtnAE.Text = "Alumnos Expulsados ";
            BtnAE.UseVisualStyleBackColor = true;
            BtnAE.Click += BtnAE_Click;
            // 
            // BtnEv
            // 
            BtnEv.Location = new Point(27, 98);
            BtnEv.Name = "BtnEv";
            BtnEv.Size = new Size(75, 23);
            BtnEv.TabIndex = 4;
            BtnEv.Text = "Evaluacion ";
            BtnEv.UseVisualStyleBackColor = true;
            BtnEv.Click += BtnEv_Click;
            // 
            // BtnAF
            // 
            BtnAF.Location = new Point(148, 98);
            BtnAF.Name = "BtnAF";
            BtnAF.Size = new Size(75, 23);
            BtnAF.TabIndex = 5;
            BtnAF.Text = "Alumnos con Altas faltas";
            BtnAF.UseVisualStyleBackColor = true;
            BtnAF.Click += BtnAF_Click;
            // 
            // BtnTotal
            // 
            BtnTotal.Location = new Point(27, 147);
            BtnTotal.Name = "BtnTotal";
            BtnTotal.Size = new Size(75, 23);
            BtnTotal.TabIndex = 6;
            BtnTotal.Text = "Total";
            BtnTotal.UseVisualStyleBackColor = true;
            BtnTotal.Click += BtnTotal_Click;
            // 
            // BtnCasos
            // 
            BtnCasos.Location = new Point(138, 147);
            BtnCasos.Name = "BtnCasos";
            BtnCasos.Size = new Size(75, 23);
            BtnCasos.TabIndex = 7;
            BtnCasos.Text = "Casos ";
            BtnCasos.UseVisualStyleBackColor = true;
            BtnCasos.Click += BtnCasos_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnCasos);
            Controls.Add(BtnTotal);
            Controls.Add(BtnAF);
            Controls.Add(BtnEv);
            Controls.Add(BtnAE);
            Controls.Add(btnZona);
            Controls.Add(BtnAr);
            Controls.Add(BtnAsis);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
        }

        #endregion

        private Button BtnAsis;
        private Button BtnAr;
        private Button btnZona;
        private Button BtnAE;
        private Button BtnEv;
        private Button BtnAF;
        private Button BtnTotal;
        private Button BtnCasos;
    }
}