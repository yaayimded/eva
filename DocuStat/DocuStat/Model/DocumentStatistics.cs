using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocuStat.Model
{
    public class DocumentStatistics
    {
        private readonly string filePath;
        public string FileContent { get; private set; }
        public Dictionary<string, int> DistinctWordCount { get; private set; }
        public int CharacterCount => FileContent.Length;
        public int NonWhiteSpaceCharacterCount { get; private set; }
        public int SentenceCount { get; private set; }
        public int ProperNounCount { get; private set; }

        #region Events

        public event EventHandler? FileContentReady;
        public event EventHandler? TextStatisticsReady;

        #endregion

        public DocumentStatistics(string filePath)
        {
            this.filePath = filePath;
            FileContent = string.Empty;
            DistinctWordCount = new Dictionary<string, int>();
        }
        public void Load()
        {
            FileContent = File.ReadAllText(filePath);
            OnFileContentReady();
            NonWhiteSpaceCharacterCount = FileContent.Count(c => !char.IsWhiteSpace(c));

            ComputeDistinctWords();
            SentenceCount = ComputeSentenceCount();
            ProperNounCount = ComputeProperNounCount();
            OnTextStatisticsReady();
        }
        private void ComputeDistinctWords()
        {
            DistinctWordCount.Clear();
            string[] words = FileContent.Split().Where(s => s.Length > 0).ToArray();

            for (int i = 0; i < words.Length; ++i)
            {
                words[i] = string.Concat(words[i].SkipWhile(c => !char.IsLetter(c)).Reverse()
                        .SkipWhile(c => !char.IsLetter(c)).Reverse());

                if (string.IsNullOrEmpty(words[i]))
                {
                    continue;
                }

                words[i] = words[i].ToLower();

                if (DistinctWordCount.ContainsKey(words[i]))
                {
                    ++DistinctWordCount[words[i]];
                }
                else
                {
                    DistinctWordCount.Add(words[i], 1);
                }
            }
        }
        private int ComputeSentenceCount()
        {
            int sentenceCount = 0;
            var marks = new char[] { '.', '!', '?' };

            for (int i = 1; i < FileContent.Length; ++i)
            {
                if (marks.Contains(FileContent[i]) && !marks.Contains(FileContent[i - 1]))
                {
                    sentenceCount++;
                }
            }

            return sentenceCount;
        }
        private int ComputeProperNounCount()
        {
            string whitespacelessContent = string.Concat(FileContent.Where(c => !char.IsWhiteSpace(c)));
            char[] marks = { '.', '!', '?' };

            int pNounCount = 0;
            for (int i = 1; i < whitespacelessContent.Length; i++)
            {
                if (char.IsUpper(whitespacelessContent[i]) && !marks.Contains(whitespacelessContent[i - 1]))
                {
                    pNounCount++;
                }
            }

            return pNounCount;
        }

        #region Private event methods
        private void OnFileContentReady()
        {
            FileContentReady?.Invoke(this, EventArgs.Empty);
        }

        private void OnTextStatisticsReady()
        {
            TextStatisticsReady?.Invoke(this, EventArgs.Empty);
        }

        #endregion
    }
}
