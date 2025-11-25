namespace _241103050_Alparslan_Gulsever
{
    partial class EbeveynBilgiForm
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
            this.components = new System.ComponentModel.Container();
            this.cocukGelisimOtomasyonDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cocukGelisimOtomasyonDataSet = new _241103050_Alparslan_Gulsever.CocukGelisimOtomasyonDataSet();
            this.ebeveynsilbtn = new System.Windows.Forms.Button();
            this.dgvEbeveynBilgi = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.cocukGelisimOtomasyonDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cocukGelisimOtomasyonDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEbeveynBilgi)).BeginInit();
            this.SuspendLayout();
            // 
            // cocukGelisimOtomasyonDataSetBindingSource
            // 
            this.cocukGelisimOtomasyonDataSetBindingSource.DataSource = this.cocukGelisimOtomasyonDataSet;
            this.cocukGelisimOtomasyonDataSetBindingSource.Position = 0;
            // 
            // cocukGelisimOtomasyonDataSet
            // 
            this.cocukGelisimOtomasyonDataSet.DataSetName = "CocukGelisimOtomasyonDataSet";
            this.cocukGelisimOtomasyonDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ebeveynsilbtn
            // 
            this.ebeveynsilbtn.Location = new System.Drawing.Point(12, 215);
            this.ebeveynsilbtn.Name = "ebeveynsilbtn";
            this.ebeveynsilbtn.Size = new System.Drawing.Size(97, 38);
            this.ebeveynsilbtn.TabIndex = 1;
            this.ebeveynsilbtn.Text = "Sil";
            this.ebeveynsilbtn.UseVisualStyleBackColor = true;
            this.ebeveynsilbtn.Click += new System.EventHandler(this.ebeveynsilbtn_Click);
            // 
            // dgvEbeveynBilgi
            // 
            this.dgvEbeveynBilgi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEbeveynBilgi.Location = new System.Drawing.Point(12, 12);
            this.dgvEbeveynBilgi.Name = "dgvEbeveynBilgi";
            this.dgvEbeveynBilgi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEbeveynBilgi.Size = new System.Drawing.Size(543, 180);
            this.dgvEbeveynBilgi.TabIndex = 2;
            // 
            // EbeveynBilgiForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(617, 314);
            this.Controls.Add(this.dgvEbeveynBilgi);
            this.Controls.Add(this.ebeveynsilbtn);
            this.Name = "EbeveynBilgiForm";
            this.Text = "EbeveynBilgi";
            this.Load += new System.EventHandler(this.EbeveynBilgiForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cocukGelisimOtomasyonDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cocukGelisimOtomasyonDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEbeveynBilgi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource cocukGelisimOtomasyonDataSetBindingSource;
        private CocukGelisimOtomasyonDataSet cocukGelisimOtomasyonDataSet;
        private System.Windows.Forms.Button ebeveynsilbtn;
        private System.Windows.Forms.DataGridView dgvEbeveynBilgi;
    }
}