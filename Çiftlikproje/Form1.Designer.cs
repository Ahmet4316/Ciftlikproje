namespace Çiftlikproje.Animal
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSellAll = new System.Windows.Forms.Button();
            this.lblcash = new System.Windows.Forms.Label();
            this.Hayvanlar = new System.Windows.Forms.ListBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnAddAnimal = new System.Windows.Forms.Button();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.Sepet = new System.Windows.Forms.ListBox();
            this.cmbgender = new System.Windows.Forms.ComboBox();
            this.txtAnimalsInfo = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSellAll
            // 
            this.btnSellAll.Location = new System.Drawing.Point(192, 223);
            this.btnSellAll.Name = "btnSellAll";
            this.btnSellAll.Size = new System.Drawing.Size(219, 40);
            this.btnSellAll.TabIndex = 0;
            this.btnSellAll.Text = "Ürün Sat";
            this.btnSellAll.UseVisualStyleBackColor = true;
            this.btnSellAll.Click += new System.EventHandler(this.btnSellAll_Click_1);
            // 
            // lblcash
            // 
            this.lblcash.AutoSize = true;
            this.lblcash.Location = new System.Drawing.Point(273, 266);
            this.lblcash.Name = "lblcash";
            this.lblcash.Size = new System.Drawing.Size(67, 16);
            this.lblcash.TabIndex = 1;
            this.lblcash.Text = "Kasa: 0TL";
            // 
            // Hayvanlar
            // 
            this.Hayvanlar.FormattingEnabled = true;
            this.Hayvanlar.ItemHeight = 16;
            this.Hayvanlar.Location = new System.Drawing.Point(13, 12);
            this.Hayvanlar.Name = "Hayvanlar";
            this.Hayvanlar.Size = new System.Drawing.Size(173, 292);
            this.Hayvanlar.TabIndex = 3;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(192, 116);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(219, 23);
            this.progressBar1.TabIndex = 4;
            // 
            // btnAddAnimal
            // 
            this.btnAddAnimal.Location = new System.Drawing.Point(192, 178);
            this.btnAddAnimal.Name = "btnAddAnimal";
            this.btnAddAnimal.Size = new System.Drawing.Size(219, 41);
            this.btnAddAnimal.TabIndex = 5;
            this.btnAddAnimal.Text = "Hayvan Ekle";
            this.btnAddAnimal.UseVisualStyleBackColor = true;
            // 
            // nudCount
            // 
            this.nudCount.Location = new System.Drawing.Point(293, 148);
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(37, 22);
            this.nudCount.TabIndex = 6;
            this.nudCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cmbType
            // 
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(192, 146);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(91, 24);
            this.cmbType.TabIndex = 7;
            // 
            // Sepet
            // 
            this.Sepet.FormattingEnabled = true;
            this.Sepet.ItemHeight = 16;
            this.Sepet.Location = new System.Drawing.Point(417, 12);
            this.Sepet.Name = "Sepet";
            this.Sepet.Size = new System.Drawing.Size(159, 292);
            this.Sepet.TabIndex = 9;
            // 
            // cmbgender
            // 
            this.cmbgender.FormattingEnabled = true;
            this.cmbgender.Location = new System.Drawing.Point(336, 148);
            this.cmbgender.Name = "cmbgender";
            this.cmbgender.Size = new System.Drawing.Size(75, 24);
            this.cmbgender.TabIndex = 10;
            // 
            // txtAnimalsInfo
            // 
            this.txtAnimalsInfo.Location = new System.Drawing.Point(192, 12);
            this.txtAnimalsInfo.Multiline = true;
            this.txtAnimalsInfo.Name = "txtAnimalsInfo";
            this.txtAnimalsInfo.Size = new System.Drawing.Size(219, 98);
            this.txtAnimalsInfo.TabIndex = 12;
            this.txtAnimalsInfo.Text = "Hayvan Bilgileri";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtAnimalsInfo);
            this.Controls.Add(this.cmbgender);
            this.Controls.Add(this.Sepet);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.nudCount);
            this.Controls.Add(this.btnAddAnimal);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.Hayvanlar);
            this.Controls.Add(this.lblcash);
            this.Controls.Add(this.btnSellAll);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSellAll;
        private System.Windows.Forms.Label lblcash;
        private System.Windows.Forms.ListBox Hayvanlar;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button btnAddAnimal;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.ListBox Sepet;
        private System.Windows.Forms.ComboBox cmbgender;
        private System.Windows.Forms.TextBox txtAnimalsInfo;
    }
}

