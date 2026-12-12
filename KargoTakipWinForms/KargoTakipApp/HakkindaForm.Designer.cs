namespace KargoTakipApp
{
    partial class HakkindaForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.TextBox txtOzet;
        private System.Windows.Forms.Button btnKapat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.txtOzet = new System.Windows.Forms.TextBox();
            this.btnKapat = new System.Windows.Forms.Button();

            this.pnlUst.SuspendLayout();
            this.SuspendLayout();

            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(610, 72);

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(16, 14);
            this.lblBaslik.Text = "Kargo Takip Otomasyonu — Proje Özeti";

            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.lblAltBaslik.Location = new System.Drawing.Point(16, 42);
            this.lblAltBaslik.Text = "Görsel Programlama II Dersi Proje Ödevi • C# (.NET Framework 4.8) ve SQL Server";

            this.txtOzet.BackColor = System.Drawing.Color.White;
            this.txtOzet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtOzet.Location = new System.Drawing.Point(16, 86);
            this.txtOzet.Multiline = true;
            this.txtOzet.Name = "txtOzet";
            this.txtOzet.ReadOnly = true;
            this.txtOzet.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOzet.Size = new System.Drawing.Size(578, 310);

            this.btnKapat.Location = new System.Drawing.Point(474, 408);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(120, 32);
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 454);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.txtOzet);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "HakkindaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Proje Hakkında";
            this.Load += new System.EventHandler(this.HakkindaForm_Load);

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
