namespace supplement
{
    partial class Form_User_Login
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.combo_type = new System.Windows.Forms.ComboBox();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.txt_surname = new System.Windows.Forms.TextBox();
            this.txt_tel = new System.Windows.Forms.MaskedTextBox();
            this.sehir = new System.Windows.Forms.Label();
            this.adres = new System.Windows.Forms.Label();
            this.txt_address = new System.Windows.Forms.TextBox();
            this.txt_points = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_kaydet = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.combo_gender = new System.Windows.Forms.ComboBox();
            this.combo_city = new System.Windows.Forms.ComboBox();
            this.btn_select = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_starting_update = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_Siparisler = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_Urunler = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 298);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Müşteri Tipi:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 343);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "İsim:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 376);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Soyİsim:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(32, 439);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "telelefon:";
            // 
            // combo_type
            // 
            this.combo_type.FormattingEnabled = true;
            this.combo_type.Items.AddRange(new object[] {
            "Bireysel",
            "Spor Salonu"});
            this.combo_type.Location = new System.Drawing.Point(87, 298);
            this.combo_type.Name = "combo_type";
            this.combo_type.Size = new System.Drawing.Size(100, 21);
            this.combo_type.TabIndex = 4;
            // 
            // txt_name
            // 
            this.txt_name.Location = new System.Drawing.Point(87, 336);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(100, 20);
            this.txt_name.TabIndex = 5;
            // 
            // txt_surname
            // 
            this.txt_surname.Location = new System.Drawing.Point(87, 369);
            this.txt_surname.Name = "txt_surname";
            this.txt_surname.Size = new System.Drawing.Size(100, 20);
            this.txt_surname.TabIndex = 6;
            // 
            // txt_tel
            // 
            this.txt_tel.Location = new System.Drawing.Point(93, 432);
            this.txt_tel.Mask = "(999) 999 99 99";
            this.txt_tel.Name = "txt_tel";
            this.txt_tel.Size = new System.Drawing.Size(100, 20);
            this.txt_tel.TabIndex = 7;
            // 
            // sehir
            // 
            this.sehir.AutoSize = true;
            this.sehir.Location = new System.Drawing.Point(32, 480);
            this.sehir.Name = "sehir";
            this.sehir.Size = new System.Drawing.Size(34, 13);
            this.sehir.TabIndex = 8;
            this.sehir.Text = "Şehir:";
            // 
            // adres
            // 
            this.adres.AutoSize = true;
            this.adres.Location = new System.Drawing.Point(32, 516);
            this.adres.Name = "adres";
            this.adres.Size = new System.Drawing.Size(37, 13);
            this.adres.TabIndex = 10;
            this.adres.Text = "Adres:";
            // 
            // txt_address
            // 
            this.txt_address.Location = new System.Drawing.Point(93, 509);
            this.txt_address.Name = "txt_address";
            this.txt_address.Size = new System.Drawing.Size(100, 20);
            this.txt_address.TabIndex = 11;
            // 
            // txt_points
            // 
            this.txt_points.Location = new System.Drawing.Point(93, 545);
            this.txt_points.Name = "txt_points";
            this.txt_points.Size = new System.Drawing.Size(100, 20);
            this.txt_points.TabIndex = 12;
            this.txt_points.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(32, 545);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Puan:";
            // 
            // btn_kaydet
            // 
            this.btn_kaydet.Location = new System.Drawing.Point(12, 593);
            this.btn_kaydet.Name = "btn_kaydet";
            this.btn_kaydet.Size = new System.Drawing.Size(88, 40);
            this.btn_kaydet.TabIndex = 14;
            this.btn_kaydet.Text = "Müşteri Kaydet";
            this.btn_kaydet.UseVisualStyleBackColor = true;
            this.btn_kaydet.Click += new System.EventHandler(this.btn_kaydet_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(32, 408);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Cinsiyet";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(911, 259);
            this.dataGridView1.TabIndex = 17;
            // 
            // combo_gender
            // 
            this.combo_gender.FormattingEnabled = true;
            this.combo_gender.Location = new System.Drawing.Point(87, 400);
            this.combo_gender.Name = "combo_gender";
            this.combo_gender.Size = new System.Drawing.Size(100, 21);
            this.combo_gender.TabIndex = 18;
            // 
            // combo_city
            // 
            this.combo_city.FormattingEnabled = true;
            this.combo_city.Location = new System.Drawing.Point(93, 472);
            this.combo_city.Name = "combo_city";
            this.combo_city.Size = new System.Drawing.Size(100, 21);
            this.combo_city.TabIndex = 19;
            // 
            // btn_select
            // 
            this.btn_select.Location = new System.Drawing.Point(118, 593);
            this.btn_select.Name = "btn_select";
            this.btn_select.Size = new System.Drawing.Size(75, 40);
            this.btn_select.TabIndex = 20;
            this.btn_select.Text = "Listele";
            this.btn_select.UseVisualStyleBackColor = true;
            this.btn_select.Click += new System.EventHandler(this.btn_select_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(12, 649);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(88, 40);
            this.btn_delete.TabIndex = 21;
            this.btn_delete.Text = "Sil";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_update
            // 
            this.btn_update.Location = new System.Drawing.Point(118, 649);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(75, 40);
            this.btn_update.TabIndex = 22;
            this.btn_update.Text = "Güncelle";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_starting_update
            // 
            this.btn_starting_update.Location = new System.Drawing.Point(76, 695);
            this.btn_starting_update.Name = "btn_starting_update";
            this.btn_starting_update.Size = new System.Drawing.Size(83, 45);
            this.btn_starting_update.TabIndex = 23;
            this.btn_starting_update.Text = "Güncelleme Başlat";
            this.btn_starting_update.UseVisualStyleBackColor = true;
            this.btn_starting_update.Click += new System.EventHandler(this.btn_starting_update_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_Siparisler);
            this.groupBox1.Location = new System.Drawing.Point(276, 311);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(149, 141);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sipariş İşlemleri";
            // 
            // btn_Siparisler
            // 
            this.btn_Siparisler.Location = new System.Drawing.Point(23, 65);
            this.btn_Siparisler.Name = "btn_Siparisler";
            this.btn_Siparisler.Size = new System.Drawing.Size(75, 23);
            this.btn_Siparisler.TabIndex = 0;
            this.btn_Siparisler.Text = "Siparişler";
            this.btn_Siparisler.UseVisualStyleBackColor = true;
            this.btn_Siparisler.Click += new System.EventHandler(this.btn_Siparisler_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_Urunler);
            this.groupBox2.Location = new System.Drawing.Point(457, 311);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(165, 141);
            this.groupBox2.TabIndex = 25;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Ürün İşlemleri";
            // 
            // btn_Urunler
            // 
            this.btn_Urunler.Location = new System.Drawing.Point(30, 60);
            this.btn_Urunler.Name = "btn_Urunler";
            this.btn_Urunler.Size = new System.Drawing.Size(75, 23);
            this.btn_Urunler.TabIndex = 0;
            this.btn_Urunler.Text = "Ürünler";
            this.btn_Urunler.UseVisualStyleBackColor = true;
            this.btn_Urunler.Click += new System.EventHandler(this.btn_Urunler_Click);
            // 
            // Form_User_Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(935, 765);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_starting_update);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.btn_select);
            this.Controls.Add(this.combo_city);
            this.Controls.Add(this.combo_gender);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btn_kaydet);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_points);
            this.Controls.Add(this.txt_address);
            this.Controls.Add(this.adres);
            this.Controls.Add(this.sehir);
            this.Controls.Add(this.txt_tel);
            this.Controls.Add(this.txt_surname);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.combo_type);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form_User_Login";
            this.Text = "Form_User_Login";
            this.Load += new System.EventHandler(this.Form_User_Login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox combo_type;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.TextBox txt_surname;
        private System.Windows.Forms.MaskedTextBox txt_tel;
        private System.Windows.Forms.Label sehir;
        private System.Windows.Forms.Label adres;
        private System.Windows.Forms.TextBox txt_address;
        private System.Windows.Forms.TextBox txt_points;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_kaydet;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox combo_gender;
        private System.Windows.Forms.ComboBox combo_city;
        private System.Windows.Forms.Button btn_select;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_starting_update;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_Siparisler;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_Urunler;
    }
}