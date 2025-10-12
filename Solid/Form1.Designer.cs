namespace Solid
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.glView1 = new Solid.GLView();
            this.SuspendLayout();
            // 
            // glView1
            // 
            this.glView1.Location = new System.Drawing.Point(63, -140);
            this.glView1.Name = "glView1";
            this.glView1.Size = new System.Drawing.Size(950, 950);
            this.glView1.TabIndex = 0;
            this.glView1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.glView1_MouseDown);
            this.glView1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.glView1_MouseMove);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1081, 705);
            this.Controls.Add(this.glView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private GLView glView1;
    }
}

