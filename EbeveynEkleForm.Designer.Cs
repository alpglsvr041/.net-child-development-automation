namespace _241103050_Alparslan_Gulsever
{
    partial class EbeveynEkleForm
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
            this.eklebtn = new System.Windows.Forms.Button();
            this.cinsiyetlbl = new System.Windows.Forms.Label();
            this.dogumtarihlbl = new System.Windows.Forms.Label();
            this.soyadlbl = new System.Windows.Forms.Label();
            this.adlbl = new System.Windows.Forms.Label();
            this.emailbox = new System.Windows.Forms.TextBox();
            this.telefonbox = new System.Windows.Forms.TextBox();
            this.soyadbox = new System.Windows.Forms.TextBox();
            this.adbox = new System.Windows.Forms.TextBox();
            this.dgvEbeveynler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEbeveynler)).BeginInit();
            this.SuspendLayout();
            // 
            // eklebtn
            // 
            this.eklebtn.Location = new System.Drawing.Point(131, 229);
            this.eklebtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.eklebtn.Name = "eklebtn";
            this.eklebtn.Size = new System.Drawing.Size(141, 32);
            this.eklebtn.TabIndex = 17;
            this.eklebtn.Text = "Ekle";
            this.eklebtn.UseVisualStyleBackColor = true;
            this.eklebtn.Click += new System.EventHandler(this.eklebtn_Click);
            // 
            // cinsiyetlbl
            // 
            this.cinsiyetlbl.AutoSize = true;
            this.cinsiyetlbl.Location = new System.Drawing.Point(53, 201);
            this.cinsiyetlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cinsiyetlbl.Name = "cinsiyetlbl";
            this.cinsiyetlbl.Size = new System.Drawing.Size(41, 16);
            this.cinsiyetlbl.TabIndex = 16;
            this.cinsiyetlbl.Text = "Email";
            // 
            // dogumtarihlbl
            // 
            this.dogumtarihlbl.AutoSize = true;
            this.dogumtarihlbl.Location = new System.Drawing.Point(39, 174);
            this.dogumtarihlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dogumtarihlbl.Name = "dogumtarihlbl";
            this.dogumtarihlbl.Size = new System.Drawing.Size(53, 16);
            this.dogumtarihlbl.TabIndex = 15;
            this.dogumtarihlbl.Text = "Telefon";
            // 
            // soyadlbl
            // 
            this.soyadlbl.AutoSize = true;
            this.soyadlbl.Location = new System.Drawing.Point(47, 142);
            this.soyadlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.soyadlbl.Name = "soyadlbl";
            this.soyadlbl.Size = new System.Drawing.Size(47, 16);
            this.soyadlbl.TabIndex = 14;
            this.soyadlbl.Text = "Soyad";
            // 
            // adlbl
            // 
            this.adlbl.AutoSize = true;
            this.adlbl.Location = new System.Drawing.Point(69, 110);
            this.adlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.adlbl.Name = "adlbl";
            this.adlbl.Size = new System.Drawing.Size(24, 16);
            this.adlbl.TabIndex = 13;
            this.adlbl.Text = "Ad";
            // 
            // emailbox
            // 
            this.emailbox.Location = new System.Drawing.Point(104, 197);
            this.emailbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.emailbox.Name = "emailbox";
            this.emailbox.Size = new System.Drawing.Size(221, 22);
            this.emailbox.TabIndex = 12;
            // 
            // telefonbox
            // 
            this.telefonbox.Location = new System.Drawing.Point(104, 165);
            this.telefonbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.telefonbox.Name = "telefonbox";
            this.telefonbox.Size = new System.Drawing.Size(221, 22);
            this.telefonbox.TabIndex = 11;
            // 
            // soyadbox
            // 
            this.soyadbox.Location = new System.Drawing.Point(104, 133);
            this.soyadbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.soyadbox.Name = "soyadbox";
            this.soyadbox.Size = new System.Drawing.Size(221, 22);
            this.soyadbox.TabIndex = 10;
            // 
            // adbox
            // 
            this.adbox.Location = new System.Drawing.Point(104, 101);
            this.adbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.adbox.Name = "adbox";
            this.adbox.Size = new System.Drawing.Size(221, 22);
            this.adbox.TabIndex = 9;
            // 
            // dgvEbeveynler
            // 
            this.dgvEbeveynler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEbeveynler.Location = new System.Drawing.Point(376, 101);
            this.dgvEbeveynler.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvEbeveynler.Name = "dgvEbeveynler";
            this.dgvEbeveynler.RowHeadersWidth = 51;
            this.dgvEbeveynler.Size = new System.Drawing.Size(449, 155);
            this.dgvEbeveynler.TabIndex = 18;
            // 
            // EbeveynEkleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(892, 384);
            this.Controls.Add(this.dgvEbeveynler);
            this.Controls.Add(this.eklebtn);
            this.Controls.Add(this.cinsiyetlbl);
            this.Controls.Add(this.dogumtarihlbl);
            this.Controls.Add(this.soyadlbl);
            this.Controls.Add(this.adlbl);
            this.Controls.Add(this.emailbox);
            this.Controls.Add(this.telefonbox);
            this.Controls.Add(this.soyadbox);
            this.Controls.Add(this.adbox);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "EbeveynEkleForm";
            this.Text = "EbeveynEkle";
            this.Load += new System.EventHandler(this.EbeveynEkleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEbeveynler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button eklebtn;
        private System.Windows.Forms.Label cinsiyetlbl;
        private System.Windows.Forms.Label dogumtarihlbl;
        private System.Windows.Forms.Label soyadlbl;
        private System.Windows.Forms.Label adlbl;
        private System.Windows.Forms.TextBox emailbox;
        private System.Windows.Forms.TextBox telefonbox;
        private System.Windows.Forms.TextBox soyadbox;
        private System.Windows.Forms.TextBox adbox;
        private System.Windows.Forms.DataGridView dgvEbeveynler;
    }
}