using DocuStat.Model;
using ELTE.DocuStat.Model;
using static System.Windows.Forms.AxHost;

namespace DocuStatView
{
    public partial class Form1 : Form
    {
        private DocumentStatistics model;

        private readonly string prefixCharacterCount;
        private readonly string prefixNonWhitespaceCount;
        private readonly string prefixSentenceCount;

        public Form1()
        {
            InitializeComponent();

            openFileDialogMenuItem.CLick += OpenDialog;

            countWordsMenuItem.Click += CountWords;

            prefixCharacterCount = characterCount.Text;
            prefixNonWhitespaceCount = characterCount2.Text;
            prefixSentenceCount = sentenceCount.Text;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
        private void OpenDialog(object sender, EventArgs e)
        { 
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = "C:\\";
                openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"; // kiiras|szuro
                openFileDialog.RestoreDirectory = true;
                if(openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        model = new DocumentStatistics(openFileDialog.FileName);
                        model.TextStatisticsReady += UpdateTextStatistics;
                        model.FileContentReady += UpdateFileContent;
                        model.Load();
                    }
                    catch (System.IO.IOException ex)
                    {
                        MessageBox.Show("File reading is unsuccessful! " + ex.Message);
                        return;
                    }
                }
            }
        }

        private void CountWords(object? sender, EventArgs e)
        {
            if(model == null || String.IsNullOrEmpty(model.FileContent))
            {
                MessageBox.Show("Filecontent is missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int minLength = Convert.ToInt32(numericUpDownLength.Value);
            int minOccurrence = Convert.ToInt32(numericUpDownOccurence.Value);

            var ignoredWords = textBoxIgnoredWords.Text.Split(',')
                        .Select(w => w.Trim().ToLower())
                        .ToList();

            var pairs = model.DistinctWordCount
                .Where(p => p.Value >= minOccurrence)
                .Where(p => p.Key.Length >= minLength)
                .Where(p => !ignoredWords.Contains(p.Key))
                .OrderByDescending(p => p.Value);

            listBox.Items.Clear();
            listBox.BeginUpdate();
            foreach (var pair in pairs)
            {
                listBox.Items.Add($"{pair.Key} : {pair.Value}");
            }
            listBox.EndUpdate();
        }

        private void UpdateTextStatistics(object? sender, EventArgs e)
        {
            characterCount.Text = $"{prefixCharacterCount} {model.CharacterCount}";
            characterCount2.Text = $"{prefixNonWhitespaceCount} {model.NonWhiteSpaceCharacterCount}";
            sentenceCount.Text = $"{prefixSentenceCount} {model.SentenceCount}";
        }

        private void UpdateFileContent(object? sender, EventArgs e)
        {
            if (model.FileContent == textBox.Text) return;

            textBox.Text = model.FileContent;
            listBox.Items.Clear();
        }
    }
}
