using System;
using System.IO;

namespace SnakeGame.Score
{
    /// <summary>
    /// Highscore'u plaintext (tek satır integer) dosyaya kaydeder/okur.
    /// </summary>
    internal sealed class FileHighscoreRepository : IHighscoreRepository
    {
        private readonly string _filePath;

        public FileHighscoreRepository(string filePath)
        {
            _filePath = filePath;
        }

        public int Load()
        {
            try
            {
                if (!File.Exists(_filePath)) return 0;
                string text = File.ReadAllText(_filePath).Trim();
                return int.TryParse(text, out int score) ? score : 0;
            }
            catch
            {
                return 0;
            }
        }

        public void Save(int score)
        {
            try
            {
                File.WriteAllText(_filePath, score.ToString());
            }
            catch
            {
                // Dosya yazma hatası oyunu durdurmamalı
            }
        }
    }
}
