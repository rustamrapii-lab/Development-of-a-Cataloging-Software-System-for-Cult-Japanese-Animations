namespace Anime_Katalog
{
    partial class AnimeEditorForm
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
            label1 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            label3 = new Label();
            txtLink = new TextBox();
            label4 = new Label();
            cmbGenre = new ComboBox();
            label5 = new Label();
            txtDescription = new TextBox();
            label6 = new Label();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnSelectImage = new Button();
            pbCover = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbCover).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(292, 9);
            label1.Name = "label1";
            label1.Size = new Size(355, 31);
            label1.TabIndex = 0;
            label1.Text = "Додавання/Редагування аніме";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(35, 70);
            label2.Name = "label2";
            label2.Size = new Size(98, 20);
            label2.TabIndex = 1;
            label2.Text = "Назва аніме:";
            // 
            // txtName
            // 
            txtName.Location = new Point(139, 67);
            txtName.Name = "txtName";
            txtName.Size = new Size(600, 27);
            txtName.TabIndex = 2;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 110);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 3;
            label3.Text = "Посилання:";
            // 
            // txtLink
            // 
            txtLink.Location = new Point(139, 107);
            txtLink.Name = "txtLink";
            txtLink.Size = new Size(600, 27);
            txtLink.TabIndex = 4;
            txtLink.TextChanged += txtLink_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(82, 150);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 5;
            label4.Text = "Жанр:";
            // 
            // cmbGenre
            // 
            cmbGenre.FormattingEnabled = true;
            cmbGenre.Items.AddRange(new object[] { "Невизначенний", "Романтичні", "Бойовик", "Комедія", "Драма", "Жахи", "Спорт", "Детектив", "Фантастика" });
            cmbGenre.Location = new Point(139, 147);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(240, 28);
            cmbGenre.TabIndex = 6;
            cmbGenre.Text = "Невизначенний";
            cmbGenre.SelectedIndexChanged += cmbGenre_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(121, 27);
            label5.TabIndex = 7;
            label5.Text = "Короткий опис:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(139, 186);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(600, 122);
            txtDescription.TabIndex = 8;
            txtDescription.TextChanged += txtDescription_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(37, 334);
            label6.Name = "label6";
            label6.Size = new Size(96, 20);
            label6.TabIndex = 9;
            label6.Text = "Обкладинка:";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(139, 394);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(162, 29);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Додати у каталог";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(344, 394);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(162, 29);
            btnSave.TabIndex = 11;
            btnSave.Text = "Зберегти зміни";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(549, 394);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(162, 29);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Видалити з каталогу";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSelectImage
            // 
            btnSelectImage.Location = new Point(139, 330);
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new Size(162, 29);
            btnSelectImage.TabIndex = 13;
            btnSelectImage.Text = "Обрати файл +";
            btnSelectImage.UseVisualStyleBackColor = true;
            btnSelectImage.Click += btnSelectImage_Click;
            // 
            // pbCover
            // 
            pbCover.BorderStyle = BorderStyle.FixedSingle;
            pbCover.Location = new Point(764, 67);
            pbCover.Margin = new Padding(0);
            pbCover.Name = "pbCover";
            pbCover.Size = new Size(175, 241);
            pbCover.SizeMode = PictureBoxSizeMode.Zoom;
            pbCover.TabIndex = 14;
            pbCover.TabStop = false;
            pbCover.Click += pbCover_Click;
            // 
            // AnimeEditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(963, 450);
            Controls.Add(pbCover);
            Controls.Add(btnSelectImage);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(btnAdd);
            Controls.Add(label6);
            Controls.Add(txtDescription);
            Controls.Add(label5);
            Controls.Add(cmbGenre);
            Controls.Add(label4);
            Controls.Add(txtLink);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AnimeEditorForm";
            Text = "AnimeEditorForm";
            ((System.ComponentModel.ISupportInitialize)pbCover).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtName;
        private Label label3;
        private TextBox txtLink;
        private Label label4;
        private ComboBox cmbGenre;
        private Label label5;
        private TextBox txtDescription;
        private Label label6;
        private Button btnAdd;
        private Button btnSave;
        private Button btnDelete;
        private Button btnSelectImage;
        private PictureBox pbCover;
    }
}