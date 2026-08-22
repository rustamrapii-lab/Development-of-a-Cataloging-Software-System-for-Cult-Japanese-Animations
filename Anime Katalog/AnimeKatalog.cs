using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;

namespace Anime_Katalog
{


    public partial class AnimeKatalog : Form
    {
        public List<AnimeData> allAnime = new List<AnimeData>();

        public AnimeKatalog()
        {
            InitializeComponent();
            LoadData();
        }

        private void btnAddAnime_Click(object sender, EventArgs e)
        {
            AnimeEditorForm editor = new AnimeEditorForm();
            if (editor.ShowDialog() == DialogResult.OK)
            {
                allAnime.Add(editor.CurrentAnime);
                UpdateDisplay(allAnime);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch?.Text ?? "";
            var filtered = allAnime.Where(a => a.Title != null && a.Title.Contains(searchText)).ToList();
            UpdateDisplay(filtered);
        }

        private void cmbGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGenre.Text == "Усі жанри")
                UpdateDisplay(allAnime);
            else
                UpdateDisplay(allAnime.Where(a => a.Genre == cmbGenre.Text).ToList());
        }

        public void UpdateDisplay(List<AnimeData> list)
        {
            flpAnimeContainer.Controls.Clear();
            foreach (var anime in list)
            {
                AnimeItem item = new AnimeItem(anime);
                item.Click += (s, e) =>
                {
                    AnimeEditorForm editor = new AnimeEditorForm(anime);
                    editor.ShowDialog();
                };
                flpAnimeContainer.Controls.Add(item);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear(); 
            UpdateDisplay(allAnime); 
        }
        private void flpAnimeContainer_Paint(object sender, PaintEventArgs e) { }
        private void AnimeKatalog_Load(object sender, EventArgs e) { }

        public void DeleteAnime(AnimeData anime)
        {
            allAnime.Remove(anime);
            SaveData();
            UpdateDisplay(allAnime);
        }

       

        private void SaveData()
        {
            string json = JsonSerializer.Serialize(allAnime);
            File.WriteAllText("anime_data.json", json);
        }

        private void LoadData()
        {
            if (File.Exists("anime_data.json"))
            {
                string json = File.ReadAllText("anime_data.json");
                allAnime = JsonSerializer.Deserialize<List<AnimeData>>(json) ?? new List<AnimeData>();
                UpdateDisplay(allAnime);
            }
        }

       

        private void AnimeKatalog_FormClosed(object sender, FormClosedEventArgs e)
        {
            SaveData();
        }
    }

    public class AnimeData
    {
        public string? Title { get; set; }
        public string? Link { get; set; }
        public string? Genre { get; set; }
        public string? Description { get; set; }
        public string? ImagePath { get; set; }

    }
}