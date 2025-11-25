namespace _241103050_Alparslan_Gulsever
{
    partial class EgitimPlanlamaForm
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
            this.gbCocukSecim = new System.Windows.Forms.GroupBox();
            this.cmbCocuklar = new System.Windows.Forms.ComboBox();
            this.gbPlan = new System.Windows.Forms.GroupBox();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.hdfbtn = new System.Windows.Forms.Button();
            this.bitislbl = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.baslangiclbl = new System.Windows.Forms.Label();
            this.txtPlanBaslik = new System.Windows.Forms.TextBox();
            this.planbasliklbl = new System.Windows.Forms.Label();
            this.gbHedefler = new System.Windows.Forms.GroupBox();
            this.dgvHedefler = new System.Windows.Forms.DataGridView();
            this.hedefSilbtn = new System.Windows.Forms.Button();
            this.txtplanaciklama = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbCocukSecim.SuspendLayout();
            this.gbPlan.SuspendLayout();
            this.gbHedefler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHedefler)).BeginInit();
            this.SuspendLayout();
            // 
            // lblbaslik
            // 
            this.lblbaslik.AutoSize = true;
            this.lblbaslik.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblbaslik.Location = new System.Drawing.Point(40, 25);
            this.lblbaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblbaslik.Name = "lblbaslik";
            this.lblbaslik.Size = new System.Drawing.Size(280, 32);
            this.lblbaslik.TabIndex = 0;
            this.lblbaslik.Text = "Eğitim Planı Oluştur";
            // 
            // gbCocukSecim
            // 
            this.gbCocukSecim.Controls.Add(this.cmbCocuklar);
            this.gbCocukSecim.Location = new System.Drawing.Point(40, 74);
            this.gbCocukSecim.Margin = new System.Windows.Forms.Padding(4);
            this.gbCocukSecim.Name = "gbCocukSecim";
            this.gbCocukSecim.Padding = new System.Windows.Forms.Padding(4);
            this.gbCocukSecim.Size = new System.Drawing.Size(297, 98);
            this.gbCocukSecim.TabIndex = 1;
            this.gbCocukSecim.TabStop = false;
            this.gbCocukSecim.Text = "Çocuk Bilgileri";
            // 
            // cmbCocuklar
            // 
            this.cmbCocuklar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCocuklar.FormattingEnabled = true;
            this.cmbCocuklar.Location = new System.Drawing.Point(8, 23);
            this.cmbCocuklar.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCocuklar.Name = "cmbCocuklar";
            this.cmbCocuklar.Size = new System.Drawing.Size(281, 24);
            this.cmbCocuklar.TabIndex = 0;
            this.cmbCocuklar.SelectedIndexChanged += new System.EventHandler(this.cmbCocuklar_SelectedIndexChanged);
            // 
            // gbPlan
            // 
            this.gbPlan.Controls.Add(this.label1);
            this.gbPlan.Controls.Add(this.txtplanaciklama);
            this.gbPlan.Controls.Add(this.dtpBitis);
            this.gbPlan.Controls.Add(this.hdfbtn);
            this.gbPlan.Controls.Add(this.bitislbl);
            this.gbPlan.Controls.Add(this.dtpBaslangic);
            this.gbPlan.Controls.Add(this.baslangiclbl);
            this.gbPlan.Controls.Add(this.txtPlanBaslik);
            this.gbPlan.Controls.Add(this.planbasliklbl);
            this.gbPlan.Location = new System.Drawing.Point(345, 74);
            this.gbPlan.Margin = new System.Windows.Forms.Padding(4);
            this.gbPlan.Name = "gbPlan";
            this.gbPlan.Padding = new System.Windows.Forms.Padding(4);
            this.gbPlan.Size = new System.Drawing.Size(559, 185);
            this.gbPlan.TabIndex = 2;
            this.gbPlan.TabStop = false;
            this.gbPlan.Text = "Plan Bilgileri";
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(160, 134);
            this.dtpBitis.Margin = new System.Windows.Forms.Padding(4);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(199, 22);
            this.dtpBitis.TabIndex = 6;
            // 
            // hdfbtn
            // 
            this.hdfbtn.Location = new System.Drawing.Point(418, 140);
            this.hdfbtn.Margin = new System.Windows.Forms.Padding(4);
            this.hdfbtn.Name = "hdfbtn";
            this.hdfbtn.Size = new System.Drawing.Size(133, 37);
            this.hdfbtn.TabIndex = 1;
            this.hdfbtn.Text = "Hedef Ekle";
            this.hdfbtn.UseVisualStyleBackColor = true;
            this.hdfbtn.Click += new System.EventHandler(this.hdfbtn_Click);
            // 
            // bitislbl
            // 
            this.bitislbl.AutoSize = true;
            this.bitislbl.Location = new System.Drawing.Point(62, 134);
            this.bitislbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.bitislbl.Name = "bitislbl";
            this.bitislbl.Size = new System.Drawing.Size(32, 16);
            this.bitislbl.TabIndex = 4;
            this.bitislbl.Text = "Bitiş";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(160, 86);
            this.dtpBaslangic.Margin = new System.Windows.Forms.Padding(4);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(199, 22);
            this.dtpBaslangic.TabIndex = 3;
            // 
            // baslangiclbl
            // 
            this.baslangiclbl.AutoSize = true;
            this.baslangiclbl.Location = new System.Drawing.Point(27, 86);
            this.baslangiclbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.baslangiclbl.Name = "baslangiclbl";
            this.baslangiclbl.Size = new System.Drawing.Size(67, 16);
            this.baslangiclbl.TabIndex = 2;
            this.baslangiclbl.Text = "Başlangıç";
            // 
            // txtPlanBaslik
            // 
            this.txtPlanBaslik.Location = new System.Drawing.Point(160, 23);
            this.txtPlanBaslik.Margin = new System.Windows.Forms.Padding(4);
            this.txtPlanBaslik.Name = "txtPlanBaslik";
            this.txtPlanBaslik.Size = new System.Drawing.Size(391, 22);
            this.txtPlanBaslik.TabIndex = 1;
            // 
            // planbasliklbl
            // 
            this.planbasliklbl.AutoSize = true;
            this.planbasliklbl.Location = new System.Drawing.Point(27, 26);
            this.planbasliklbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.planbasliklbl.Name = "planbasliklbl";
            this.planbasliklbl.Size = new System.Drawing.Size(78, 16);
            this.planbasliklbl.TabIndex = 0;
            this.planbasliklbl.Text = "Plan Başlığı";
            // 
            // gbHedefler
            // 
            this.gbHedefler.Controls.Add(this.dgvHedefler);
            this.gbHedefler.Controls.Add(this.hedefSilbtn);
            this.gbHedefler.Location = new System.Drawing.Point(40, 267);
            this.gbHedefler.Margin = new System.Windows.Forms.Padding(4);
            this.gbHedefler.Name = "gbHedefler";
            this.gbHedefler.Padding = new System.Windows.Forms.Padding(4);
            this.gbHedefler.Size = new System.Drawing.Size(1126, 491);
            this.gbHedefler.TabIndex = 3;
            this.gbHedefler.TabStop = false;
            this.gbHedefler.Text = "Hedefler";
            // 
            // dgvHedefler
            // 
            this.dgvHedefler.BackgroundColor = System.Drawing.Color.White;
            this.dgvHedefler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHedefler.Location = new System.Drawing.Point(8, 23);
            this.dgvHedefler.Margin = new System.Windows.Forms.Padding(4);
            this.dgvHedefler.Name = "dgvHedefler";
            this.dgvHedefler.RowHeadersWidth = 51;
            this.dgvHedefler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHedefler.Size = new System.Drawing.Size(1110, 415);
            this.dgvHedefler.TabIndex = 4;
            // 
            // hedefSilbtn
            // 
            this.hedefSilbtn.Location = new System.Drawing.Point(985, 446);
            this.hedefSilbtn.Margin = new System.Windows.Forms.Padding(4);
            this.hedefSilbtn.Name = "hedefSilbtn";
            this.hedefSilbtn.Size = new System.Drawing.Size(133, 37);
            this.hedefSilbtn.TabIndex = 2;
            this.hedefSilbtn.Text = "Sil";
            this.hedefSilbtn.UseVisualStyleBackColor = true;
            this.hedefSilbtn.Click += new System.EventHandler(this.hedefSilbtn_Click);
            // 
            // txtplanaciklama
            // 
            this.txtplanaciklama.Location = new System.Drawing.Point(160, 53);
            this.txtplanaciklama.Margin = new System.Windows.Forms.Padding(4);
            this.txtplanaciklama.Name = "txtplanaciklama";
            this.txtplanaciklama.Size = new System.Drawing.Size(391, 22);
            this.txtplanaciklama.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 56);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Açıklama";
            // 
            // EgitimPlanlamaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1179, 771);
            this.Controls.Add(this.gbHedefler);
            this.Controls.Add(this.gbPlan);
            this.Controls.Add(this.gbCocukSecim);
            this.Controls.Add(this.lblbaslik);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "EgitimPlanlamaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Eğitim Planlama ";
            this.Load += new System.EventHandler(this.EgitimPlanlamaForm_Load);
            this.gbCocukSecim.ResumeLayout(false);
            this.gbPlan.ResumeLayout(false);
            this.gbPlan.PerformLayout();
            this.gbHedefler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHedefler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblbaslik;
        private System.Windows.Forms.GroupBox gbCocukSecim;
        private System.Windows.Forms.ComboBox cmbCocuklar;
        private System.Windows.Forms.GroupBox gbPlan;
        private System.Windows.Forms.Label planbasliklbl;
        private System.Windows.Forms.Label baslangiclbl;
        private System.Windows.Forms.TextBox txtPlanBaslik;
        private System.Windows.Forms.Label bitislbl;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.GroupBox gbHedefler;
        private System.Windows.Forms.Button hedefSilbtn;
        private System.Windows.Forms.Button hdfbtn;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.DataGridView dgvHedefler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtplanaciklama;
    }
}