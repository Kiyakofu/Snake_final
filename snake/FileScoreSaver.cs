using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace snake
{

    public class FileScoreSaver : IScoreSaver
    {
        private readonly string _txtFilePath = "history.txt";
        private readonly string _jsonFilePath = "scores.json";

        public void SaveScore(int score)
        {
            GameResult newResult = new GameResult
            {
                PlayedAt = DateTime.Now,
                Score = score
            };

            string logLine = $"[{newResult.PlayedAt:dd.MM.yyyy HH:mm:ss}] Счет: {newResult.Score}{Environment.NewLine}";
            File.AppendAllText(_txtFilePath, logLine);

            List<GameResult> allResults = LoadAllFromJson();
            allResults.Add(newResult);

            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

            string jsonString = JsonSerializer.Serialize(allResults, options);

            File.WriteAllText(_jsonFilePath, jsonString);
        }

        public int GetHighScore()
        {
            List<GameResult> allResults = LoadAllFromJson();

            if (allResults.Count == 0)
                return 0;

            return allResults.Max(result => result.Score);
        }

        private List<GameResult> LoadAllFromJson()
        {
            if (!File.Exists(_jsonFilePath))
                return new List<GameResult>();

            string jsonString = File.ReadAllText(_jsonFilePath);

            if (string.IsNullOrWhiteSpace(jsonString))
                return new List<GameResult>();
            return JsonSerializer.Deserialize<List<GameResult>>(jsonString) ?? new List<GameResult>();
        }
    }
}
