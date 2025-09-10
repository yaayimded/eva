namespace DocuStat.Model;

public class DocumentStatistics
{ 
        private string filePath;
        
        public string fileContent { get; private set; }
        
        public Dictionary<string, int> DistinctWordCount { get; private set; }

        public int CharacterCount => fileContent.Length;
        
        public int NonWhiteSpaceCharacterCount { get; private set; }
        
        public int SentenceCount { get; private set; }

        public DocumentStatistics(string filePath)
        {
                this.filePath = filePath;
                fileContent = string.Empty;
                DistinctWordCount = new Dictionary<string, int>();
        }

        public void Load()
        {
                fileContent = File.ReadAllText(filePath);
                
                ComputeDistinctWords();

                // ja kicsit benabban a lenti
                foreach (var pair in DistinctWordCount)
                {
                        NonWhiteSpaceCharacterCount += pair.Value * pair.Key.Length;
                }
                
                //NonWhiteSpaceCharacterCount = FileContent.Count(x => !char.IsWhiteSpace(x));
        }

        private void ComputeDistinctWords()
        {
                DistinctWordCount.Clear();
                
                string[] words = fileContent.Split(' ').Where(x => x.Length > 0).ToArray();

                for (int i = 0; i < words.Length; i++)
                {
                        // igy biztosan minden lekerul rola, oda-vissza is megnezzuk
                        words[i] = string.Concat(words[i].SkipWhile(x => !char.IsLetter(x)).Reverse().SkipWhile(x => !char.IsLetter(x)).Reverse());
                        
                        if(string.IsNullOrEmpty(words[i])) { continue; }
                        
                        words[i] = words[i].ToLower();

                        if (DistinctWordCount.ContainsKey(words[i])) { DistinctWordCount[words[i]]++; }
                        else { DistinctWordCount.Add(words[i], 1); }
                }
        }

        private int ComputeSentenceCount()
        {
                foreach (var pair in DistinctWordCount)
                {
                        if (pair.Key.Contains('.') || pair.Key.Contains('!') || pair.Key.Contains('?'))
                                SentenceCount += pair.Value;
                }
                
                return SentenceCount;
        }
}