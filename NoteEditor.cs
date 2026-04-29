using System;
using System.Windows.Forms;

namespace Darhan
{
    public class NoteEditor : Form
    {
        private TextBox txtTitle;
        private TextBox txtContent;
        private Button btnOk;
        private Button btnCancel;

        public string NoteTitle { get; set; }
        public string NoteContent { get; set; }

        public NoteEditor()
        {
            this.Text = "Редактор заметки";
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.MinimumSize = new System.Drawing.Size(400, 300);

            txtTitle = new TextBox() { Left = 10, Top = 10, Width = 470 };
            txtContent = new TextBox() { Left = 10, Top = 40, Width = 470, Height = 300, Multiline = true, ScrollBars = ScrollBars.Vertical };
            btnOk = new Button() { Left = 320, Top = 350, Width = 75, Text = "OK" };
            btnCancel = new Button() { Left = 400, Top = 350, Width = 75, Text = "Отмена" };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += BtnCancel_Click;

            this.Controls.Add(txtTitle);
            this.Controls.Add(txtContent);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.Load += NoteEditor_Load;
        }

        private void NoteEditor_Load(object sender, EventArgs e)
        {
            txtTitle.Text = NoteTitle ?? "";
            txtContent.Text = NoteContent ?? "";
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            NoteTitle = txtTitle.Text.Trim();
            NoteContent = txtContent.Text;
            if (string.IsNullOrEmpty(NoteTitle))
            {
                MessageBox.Show("Заголовок не может быть пустым", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
