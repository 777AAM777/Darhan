using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Darhan
{
    public partial class Form1 : Form
    {
        private List<Note> notes = new List<Note>();
        private BindingSource bs = new BindingSource();
        public Form1()
        {
            InitializeComponent();
            bs.DataSource = notes;
            lstNotes.DataSource = bs;
            lstNotes.DisplayMember = "Title";
            // sample notes
            notes.Add(new Note { Title = "Привет", Content = "Это пример заметки. Дважды нажмите Изменить для правки." });
            notes.Add(new Note { Title = "Покупки", Content = "- Хлеб\r\n- Молоко\r\n- Яйца" });
            bs.ResetBindings(false);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Поиск...")
            {
                txtSearch.Text = "";
                txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
                txtSearch.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Поиск...";
                txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
                txtSearch.ForeColor = System.Drawing.Color.Gray;
                bs.DataSource = notes;
                bs.ResetBindings(false);
            }
        }

        private void lstNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            var n = lstNotes.SelectedItem as Note;
            if (n == null)
            {
                lblTitle.Text = "Выберите заметку";
                txtPreview.Text = "";
            }
            else
            {
                lblTitle.Text = n.Title;
                txtPreview.Text = n.Content;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var dlg = new NoteEditor())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    notes.Add(new Note { Title = dlg.NoteTitle, Content = dlg.NoteContent });
                    bs.ResetBindings(false);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var n = lstNotes.SelectedItem as Note;
            if (n == null) return;
            using (var dlg = new NoteEditor())
            {
                dlg.NoteTitle = n.Title;
                dlg.NoteContent = n.Content;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    n.Title = dlg.NoteTitle;
                    n.Content = dlg.NoteContent;
                    bs.ResetBindings(false);
                    lstNotes.Refresh();
                    lstNotes_SelectedIndexChanged(this, EventArgs.Empty);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var n = lstNotes.SelectedItem as Note;
            if (n == null) return;
            var res = MessageBox.Show("Удалить выбранную заметку?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res == DialogResult.Yes)
            {
                notes.Remove(n);
                bs.ResetBindings(false);
                txtPreview.Text = "";
                lblTitle.Text = "Выберите заметку";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var q = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(q))
            {
                bs.DataSource = notes;
            }
            else
            {
                bs.DataSource = notes.Where(x => x.Title.ToLower().Contains(q) || x.Content.ToLower().Contains(q)).ToList();
            }
            bs.ResetBindings(false);
        }
    }

    public class Note
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public override string ToString() => Title;
    }
}
