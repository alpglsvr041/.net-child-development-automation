namespace _241103050_Alparslan_Gulsever
{
    partial class CocukEkleForm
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
            this.adbox = new System.Windows.Forms.TextBox();
            this.soyadbox = new System.Windows.Forms.TextBox();
            this.dogumtarihbox = new System.Windows.Forms.TextBox();
            this.cinsiyetbox = new System.Windows.Forms.TextBox();
            this.adlbl = new System.Windows.Forms.Label();
            this.soyadlbl = new System.Windows.Forms.Label();
            this.dogumtarihlbl = new System.Windows.Forms.Label();
            this.cinsiyetlbl = new System.Windows.Forms.Label();
            this.eklebtn = new System.Windows.Forms.Button();
            this.dgvCocuklar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCocuklar)).BeginInit();
            this.SuspendLayout();
            // 
            // adbox
            // 
            this.adbox.Location = new System.Drawing.Point(91, 52);
            this.adbox.Name = "adbox";
            this.adbox.Size = new System.Drawing.Size(136, 20);
            this.adbox.TabIndex = 0;
            // 
            // soyadbox
            // 
            this.soyadbox.Location = new System.Drawing.Point(91, 78);
            this.soyadbox.Name = "soyadbox";
            this.soyadbox.Size = new System.Drawing.Size(136, 20);
            this.soyadbox.TabIndex = 1;
            // 
            // dogumtarihbox
            // 
            this.dogumtarihbox.Location = new System.Drawing.Point(91, 104);
            this.dogumtarihbox.Name = "dogumtarihbox";
            this.dogumtarihbox.Size = new System.Drawing.Size(136, 20);
            this.dogumtarihbox.TabIndex = 2;
            // 
            // cinsiyetbox
            // 
            this.cinsiyetbox.Location = new System.Drawing.Point(91, 130);
            this.cinsiyetbox.Name = "cinsiyetbox";
            this.cinsiyetbox.Size = new System.Drawing.Size(136, 20);
            this.cinsiyetbox.TabIndex = 3;
            // 
            // adlbl
            // 
            this.adlbl.AutoSize = true;
            this.adlbl.Location = new System.Drawing.Point(65, 59);
            this.adlbl.Name = "adlbl";
            this.adlbl.Size = new System.Drawing.Size(20, 13);
            this.adlbl.TabIndex = 4;
            this.adlbl.Text = "Ad";
            // 
            // soyadlbl
            // 
            this.soyadlbl.AutoSize = true;
            this.soyadlbl.Location = new System.Drawing.Point(48, 85);
            this.soyadlbl.Name = "soyadlbl";
            this.soyadlbl.Size = new System.Drawing.Size(37, 13);
            this.soyadlbl.TabIndex = 5;
            this.soyadlbl.Text = "Soyad";
            // 
            // dogumtarihlbl
            // 
            this.dogumtarihlbl.AutoSize = true;
            this.dogumtarihlbl.Location = new System.Drawing.Point(15, 111);
            this.dogumtarihlbl.Name = "dogumtarihlbl";
            this.dogumtarihlbl.Size = new System.Drawing.Size(70, 13);
            this.dogumtarihlbl.TabIndex = 6;
            this.dogumtarihlbl.Text = "Doğum Tarihi";
            // 
            // cinsiyetlbl
            // 
            this.cinsiyetlbl.AutoSize = true;
            this.cinsiyetlbl.Location = new System.Drawing.Point(42, 133);
            this.cinsiyetlbl.Name = "cinsiyetlbl";
            this.cinsiyetlbl.Size = new System.Drawing.Size(43, 13);
            this.cinsiyetlbl.TabIndex = 7;
            this.cinsiyetlbl.Text = "Cinsiyet";
            // 
            // eklebtn
            // 
            this.eklebtn.Location = new System.Drawing.Point(111, 156);
            this.eklebtn.Name = "eklebtn";
            this.eklebtn.Size = new System.Drawing.Size(75, 23);
            this.eklebtn.TabIndex = 8;
            this.eklebtn.Text = "Ekle";
            this.eklebtn.UseVisualStyleBackColor = true;
            this.eklebtn.Click += new System.EventHandler(this.eklebtn_Click);
            // 
            // dgvCocuklar
            // 
            this.dgvCocuklar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCocuklar.Location = new System.Drawing.Point(311, 55);
            this.dgvCocuklar.Name = "dgvCocuklar";
            this.dgvCocuklar.Size = new System.Drawing.Size(293, 209);
            this.dgvCocuklar.TabIndex = 9;
            // 
            // CocukEkleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(658, 276);
            this.Controls.Add(this.dgvCocuklar);
            this.Controls.Add(this.eklebtn);
            this.Controls.Add(this.cinsiyetlbl);
            this.Controls.Add(this.dogumtarihlbl);
            this.Controls.Add(this.soyadlbl);
            this.Controls.Add(this.adlbl);
            this.Controls.Add(this.cinsiyetbox);
            this.Controls.Add(this.dogumtarihbox);
            this.Controls.Add(this.soyadbox);
            this.Controls.Add(this.adbox);
            this.Name = "CocukEkleForm";
            this.Text = "CocukEkle";
            this.Load += new System.EventHandler(this.CocukEkleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCocuklar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox adbox;
        private System.Windows.Forms.TextBox soyadbox;
        private System.Windows.Forms.TextBox dogumtarihbox;
        private System.Windows.Forms.TextBox cinsiyetbox;
        private System.Windows.Forms.Label adlbl;
        private System.Windows.Forms.Label soyadlbl;
        private System.Windows.Forms.Label dogumtarihlbl;
        private System.Windows.Forms.Label cinsiyetlbl;
        private System.Windows.Forms.Button eklebtn;
        private System.Windows.Forms.DataGridView dgvCocuklar;
    }
}