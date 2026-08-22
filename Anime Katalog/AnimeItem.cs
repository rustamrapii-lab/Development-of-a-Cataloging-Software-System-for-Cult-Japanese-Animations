using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Anime_Katalog
{
    public partial class AnimeItem : UserControl
    {
        public AnimeData associatedAnime;

        public AnimeItem(AnimeData anime) 
        {
            InitializeComponent();
            this.associatedAnime = anime;
            lblTitle.Text = anime.Title;

            if (!string.IsNullOrEmpty(anime.ImagePath) && System.IO.File.Exists(anime.ImagePath))
            {
                pbCover.ImageLocation = anime.ImagePath;
                pbCover.SizeMode = PictureBoxSizeMode.Zoom;
                pbCover.Cursor = Cursors.Hand;
            }

            lblTitle.Click += OpenEditor;
            pbCover.Click += OpenEditor;
        }
       
        private void OpenEditor(object sender, EventArgs e)
        {
            AnimeEditorForm editor = new AnimeEditorForm(this.associatedAnime);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                lblTitle.Text = associatedAnime.Title;
                if (!string.IsNullOrEmpty(associatedAnime.ImagePath) && System.IO.File.Exists(associatedAnime.ImagePath))
                {
                    pbCover.ImageLocation = associatedAnime.ImagePath;
                }
            }
        }
    }
}
 
