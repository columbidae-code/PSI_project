using System;
using System.Collections.Generic;
using System.Text;

namespace beveikZinojau.lt.Models
{
    public class GameSession<TKey> where TKey : notnull, IEquatable<TKey>
    {

        private readonly object Sync = new();
        private readonly HashSet<TKey> usedQuestions = new();
        private readonly Dictionary<Guid, PlayerProgress> players = new();


        private int generatedQuestions = 0;
        public int QuestionCount { get; }
        public IReadOnlyList<string> QuestionTypes { get; }
        public string? UserId { get; }




        public GameSession(
            int questionCount,
            List<string> questionTypes,
            string? userId)
        {
            QuestionCount = questionCount;
            QuestionTypes = Array.AsReadOnly(questionTypes.ToArray());
            UserId = userId;
        }

        public bool TryRecordQuestion(
            TKey questionKey,
            out int questionNumber)
        {
            lock (Sync)
            {
                if (generatedQuestions >= QuestionCount ||
                    !usedQuestions.Add(questionKey))
                {
                    questionNumber = 0;
                    return false;
                }

                generatedQuestions++;
                questionNumber = generatedQuestions;
                return true;
            }
        }


        public Guid AddPlayer()
        {
            lock (Sync)
            {
                Guid playerId = Guid.NewGuid();
                players.Add(playerId, new PlayerProgress());

                return playerId;
            }
        }

        public bool HasPlayer(Guid playerId)
        {
            lock (Sync)
            {
                return players.ContainsKey(playerId);
            }
        }

        public int RecordAnswer(Guid playerId, bool isCorrect, int points, double answerTimeSeconds)
        {
            lock (Sync)
            {
                PlayerProgress progress = players[playerId];
                progress.RecordAnswer(isCorrect, points, answerTimeSeconds);

                return progress.Points;
            }
        }

        public PlayerStats? GetPlayerStats(Guid playerId)
        {
            lock (Sync)
            {
                if (!players.TryGetValue(playerId, out var progress))
                    return null;

                return new PlayerStats(
                    progress.AnsweredQuestions,
                    progress.CorrectAnswers,
                    progress.Points,
                    progress.TotalAnswerTimeSeconds);
            }
        }
        //True only for the first caller
        public bool TryMarkSaved(Guid playerId)
        {
            lock (Sync)
            {
                if (!players.TryGetValue(playerId, out var progress) || progress.Saved)
                    return false;
                progress.Saved = true;
                return true;
            }
        }

        // Used when the database write failed so the save can be retried
        public void UnmarkSaved(Guid playerId)
        {
            lock (Sync)
            {
                if (players.TryGetValue(playerId, out var progress))
                    progress.Saved = false;
            }
        }
        public bool IsFull
        {
            get
            {
                lock (Sync)
                    return generatedQuestions >= QuestionCount;
            }
        }
    }

    public class GameSession<TKey, TCategory> : GameSession<TKey> 
        where TKey : IEquatable<TKey>
    {
        public IReadOnlyList<TCategory> Categories { get; }
        public GameSession(int questionCount, IEnumerable<TCategory> categories, List<string> questionTypes, string? userId) : base(questionCount, questionTypes, userId)
        {
            ArgumentNullException.ThrowIfNull(categories);
            Categories = Array.AsReadOnly(categories.ToArray());
        }

    }

}
