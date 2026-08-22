using System;
using System.Windows.Forms;

namespace Anime_Katalog
{
    public partial class AnimeEditorForm : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public AnimeData CurrentAnime { get; set; } = new AnimeData();

        public AnimeEditorForm() { InitializeComponent(); }

        public AnimeEditorForm(AnimeData anime)
        {
            InitializeComponent();
            CurrentAnime = anime;
            txtName.Text = anime.Title;
            txtLink.Text = anime.Link;
            cmbGenre.Text = anime.Genre;
            txtDescription.Text = anime.Description;

            if (!string.IsNullOrEmpty(anime.ImagePath) && System.IO.File.Exists(anime.ImagePath))
            {
                pbCover.ImageLocation = anime.ImagePath;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Будь ласка, введіть назву аніме!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus(); 
                return; 
            }

            CurrentAnime.Title = txtName.Text;
            CurrentAnime.Link = txtLink.Text;
            CurrentAnime.Genre = cmbGenre.Text;
            CurrentAnime.Description = txtDescription.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e) { }
        private void txtLink_TextChanged(object sender, EventArgs e) { }
        private void cmbGenre_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtDescription_TextChanged(object sender, EventArgs e) { }
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Будь ласка, введіть назву аніме!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return; 
            }

            CurrentAnime.Title = txtName.Text;
            CurrentAnime.Link = txtLink.Text;
            CurrentAnime.Genre = cmbGenre.Text;
            CurrentAnime.Description = txtDescription.Text;

            
            if (Application.OpenForms["AnimeKatalog"] is AnimeKatalog parent)
            {
                parent.UpdateDisplay(parent.allAnime);
            }

            this.Close();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (Application.OpenForms["AnimeKatalog"] is AnimeKatalog parent)
            {

                parent.DeleteAnime(this.CurrentAnime);
                this.Close();
            }
        }
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                 
                    CurrentAnime.ImagePath = ofd.FileName;

                    pbCover.ImageLocation = ofd.FileName;

                }
            }
        }

        private void pbCover_Click(object sender, EventArgs e)
        {

        }
    }
}