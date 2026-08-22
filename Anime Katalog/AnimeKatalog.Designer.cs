namespace Anime_Katalog
{
    partial class AnimeKatalog
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            cmbGenre = new ComboBox();
            btnAddAnime = new Button();
            flpAnimeContainer = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(198, 35);
            label1.TabIndex = 0;
            label1.Text = "Anime Katalog";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 58);
            label2.Name = "label2";
            label2.Size = new Size(105, 20);
            label2.TabIndex = 1;
            label2.Text = "Знайти аніме:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 92);
            label3.Name = "label3";
            label3.Size = new Size(138, 20);
            label3.TabIndex = 2;
            label3.Text = "Пошук за жанром:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(123, 55);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(907, 27);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1036, 53);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(1136, 53);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 5;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // cmbGenre
            // 
            cmbGenre.FormattingEnabled = true;
            cmbGenre.Items.AddRange(new object[] { "Усі жанри", "Невизначенний", "Романтичні", "Бойовик", "Комедія", "Драма", "Жахи", "Спорт", "Детектив", "Фантастика" });
            cmbGenre.Location = new Point(156, 89);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(286, 28);
            cmbGenre.TabIndex = 6;
            cmbGenre.Text = "Усі жанри";
            cmbGenre.SelectedIndexChanged += cmbGenre_SelectedIndexChanged;
            // 
            // btnAddAnime
            // 
            btnAddAnime.Location = new Point(457, 88);
            btnAddAnime.Name = "btnAddAnime";
            btnAddAnime.Size = new Size(199, 29);
            btnAddAnime.TabIndex = 7;
            btnAddAnime.Text = "Додати до каталогу";
            btnAddAnime.UseVisualStyleBackColor = true;
            btnAddAnime.Click += btnAddAnime_Click;
            // 
            // flpAnimeContainer
            // 
            flpAnimeContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpAnimeContainer.AutoScroll = true;
            flpAnimeContainer.Location = new Point(12, 142);
            flpAnimeContainer.Name = "flpAnimeContainer";
            flpAnimeContainer.Padding = new Padding(9, 15, 9, 15);
            flpAnimeContainer.Size = new Size(1218, 602);
            flpAnimeContainer.TabIndex = 8;
            flpAnimeContainer.Paint += flpAnimeContainer_Paint;
            // 
            // AnimeKatalog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1242, 756);
            Controls.Add(flpAnimeContainer);
            Controls.Add(btnAddAnime);
            Controls.Add(cmbGenre);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AnimeKatalog";
            Text = "Form1";
            FormClosed += AnimeKatalog_FormClosed;
            Load += AnimeKatalog_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private ComboBox cmbGenre;
        private Button btnAddAnime;
        private FlowLayoutPanel flpAnimeContainer;
    }
}
