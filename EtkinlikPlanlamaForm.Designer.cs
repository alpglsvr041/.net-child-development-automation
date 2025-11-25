namespace _241103050_Alparslan_Gulsever
{
    partial class EtkinlikPlanlamaForm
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
            this.lblbaslik = new System.Windows.Forms.Label();
            this.gbEtkinlik = new System.Windows.Forms.GroupBox();
            this.etkbtn = new System.Windows.Forms.Button();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.etkbaslangiclbl = new System.Windows.Forms.Label();
            this.txtPlanBaslik = new System.Windows.Forms.TextBox();
            this.Etkinlikbasliklbl = new System.Windows.Forms.Label();
            this.gbHedefler = new System.Windows.Forms.GroupBox();
            this.dgEtkinlik = new System.Windows.Forms.DataGridView();
            this.etkSilbtn = new System.Windows.Forms.Button();
            this.txtaciklama = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbEtkinlik.SuspendLayout();
            this.gbHedefler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEtkinlik)).BeginInit();
            this.SuspendLayout();
            // 
            // lblbaslik
            // 
            this.lblbaslik.AutoSize = true;
            this.lblbaslik.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblbaslik.Location = new System.Drawing.Point(16, 11);
            this.lblbaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblbaslik.Name = "lblbaslik";
            this.lblbaslik.Size = new System.Drawing.Size(292, 32);
            this.lblbaslik.TabIndex = 1;
            this.lblbaslik.Text = "Etkinlik Planı Oluştur";
            // 
            // gbEtkinlik
            // 
            this.gbEtkinlik.Controls.Add(this.txtaciklama);
            this.gbEtkinlik.Controls.Add(this.label1);
            this.gbEtkinlik.Controls.Add(this.etkbtn);
            this.gbEtkinlik.Controls.Add(this.dtpTarih);
            this.gbEtkinlik.Controls.Add(this.etkbaslangiclbl);
            this.gbEtkinlik.Controls.Add(this.txtPlanBaslik);
            this.gbEtkinlik.Controls.Add(this.Etkinlikbasliklbl);
            this.gbEtkinlik.Location = new System.Drawing.Point(22, 63);
            this.gbEtkinlik.Margin = new System.Windows.Forms.Padding(4);
            this.gbEtkinlik.Name = "gbEtkinlik";
            this.gbEtkinlik.Padding = new System.Windows.Forms.Padding(4);
            this.gbEtkinlik.Size = new System.Drawing.Size(1107, 185);
            this.gbEtkinlik.TabIndex = 3;
            this.gbEtkinlik.TabStop = false;
            this.gbEtkinlik.Text = "Etkinlik Bilgileri";
            // 
            // etkbtn
            // 
            this.etkbtn.Location = new System.Drawing.Point(154, 130);
            this.etkbtn.Margin = new System.Windows.Forms.Padding(4);
            this.etkbtn.Name = "etkbtn";
            this.etkbtn.Size = new System.Drawing.Size(133, 37);
            this.etkbtn.TabIndex = 1;
            this.etkbtn.Text = "Etkinlik Ekle";
            this.etkbtn.UseVisualStyleBackColor = true;
            this.etkbtn.Click += new System.EventHandler(this.etkbtn_Click_1);
            // 
            // dtpTarih
            // 
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(154, 97);
            this.dtpTarih.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(199, 22);
            this.dtpTarih.TabIndex = 3;
            // 
            // etkbaslangiclbl
            // 
            this.etkbaslangiclbl.AutoSize = true;
            this.etkbaslangiclbl.Location = new System.Drawing.Point(73, 103);
            this.etkbaslangiclbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.etkbaslangiclbl.Name = "etkbaslangiclbl";
            this.etkbaslangiclbl.Size = new System.Drawing.Size(38, 16);
            this.etkbaslangiclbl.TabIndex = 2;
            this.etkbaslangiclbl.Text = "Tarih";
            // 
            // txtPlanBaslik
            // 
            this.txtPlanBaslik.Location = new System.Drawing.Point(160, 37);
            this.txtPlanBaslik.Margin = new System.Windows.Forms.Padding(4);
            this.txtPlanBaslik.Name = "txtPlanBaslik";
            this.txtPlanBaslik.Size = new System.Drawing.Size(399, 22);
            this.txtPlanBaslik.TabIndex = 1;
            // 
            // Etkinlikbasliklbl
            // 
            this.Etkinlikbasliklbl.AutoSize = true;
            this.Etkinlikbasliklbl.Location = new System.Drawing.Point(27, 37);
            this.Etkinlikbasliklbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Etkinlikbasliklbl.Name = "Etkinlikbasliklbl";
            this.Etkinlikbasliklbl.Size = new System.Drawing.Size(93, 16);
            this.Etkinlikbasliklbl.TabIndex = 0;
            this.Etkinlikbasliklbl.Text = "Etkinlik Başlığı";
            // 
            // gbHedefler
            // 
            this.gbHedefler.Controls.Add(this.dgEtkinlik);
            this.gbHedefler.Controls.Add(this.etkSilbtn);
            this.gbHedefler.Location = new System.Drawing.Point(21, 266);
            this.gbHedefler.Margin = new System.Windows.Forms.Padding(4);
            this.gbHedefler.Name = "gbHedefler";
            this.gbHedefler.Padding = new System.Windows.Forms.Padding(4);
            this.gbHedefler.Size = new System.Drawing.Size(1107, 292);
            this.gbHedefler.TabIndex = 4;
            this.gbHedefler.TabStop = false;
            this.gbHedefler.Text = "Etkinlikler";
            // 
            // dgEtkinlik
            // 
            this.dgEtkinlik.BackgroundColor = System.Drawing.Color.White;
            this.dgEtkinlik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgEtkinlik.Location = new System.Drawing.Point(27, 37);
            this.dgEtkinlik.Margin = new System.Windows.Forms.Padding(4);
            this.dgEtkinlik.Name = "dgEtkinlik";
            this.dgEtkinlik.RowHeadersWidth = 51;
            this.dgEtkinlik.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgEtkinlik.Size = new System.Drawing.Size(1072, 202);
            this.dgEtkinlik.TabIndex = 3;
            // 
            // etkSilbtn
            // 
            this.etkSilbtn.Location = new System.Drawing.Point(27, 247);
            this.etkSilbtn.Margin = new System.Windows.Forms.Padding(4);
            this.etkSilbtn.Name = "etkSilbtn";
            this.etkSilbtn.Size = new System.Drawing.Size(133, 37);
            this.etkSilbtn.TabIndex = 2;
            this.etkSilbtn.Text = "Sil";
            this.etkSilbtn.UseVisualStyleBackColor = true;
            this.etkSilbtn.Click += new System.EventHandler(this.etkSilbtn_Click);
            // 
            // txtaciklama
            // 
            this.txtaciklama.Location = new System.Drawing.Point(160, 67);
            this.txtaciklama.Margin = new System.Windows.Forms.Padding(4);
            this.txtaciklama.Name = "txtaciklama";
            this.txtaciklama.Size = new System.Drawing.Size(399, 22);
            this.txtaciklama.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 67);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "açıklama";
            // 
            // EtkinlikPlanlamaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 624);
            this.Controls.Add(this.gbHedefler);
            this.Controls.Add(this.gbEtkinlik);
            this.Controls.Add(this.lblbaslik);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "EtkinlikPlanlamaForm";
            this.Text = "EtkinlikPlanlamaForm";
            this.gbEtkinlik.ResumeLayout(false);
            this.gbEtkinlik.PerformLayout();
            this.gbHedefler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgEtkinlik)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblbaslik;
        private System.Windows.Forms.GroupBox gbEtkinlik;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label etkbaslangiclbl;
        private System.Windows.Forms.TextBox txtPlanBaslik;
        private System.Windows.Forms.Label Etkinlikbasliklbl;
        private System.Windows.Forms.GroupBox gbHedefler;
        private System.Windows.Forms.Button etkSilbtn;
        private System.Windows.Forms.Button etkbtn;
        private System.Windows.Forms.DataGridView dgEtkinlik;
        private System.Windows.Forms.TextBox txtaciklama;
        private System.Windows.Forms.Label label1;
    }
}