using System;
using System.Collections.Generic;
using UnityEngine;

namespace PDTwin.AITutor
{
    internal static class AITutorConversationStore
    {
        public const int MaxSavedQuestions = 10;
        private const string StorageKey = "PDTwin.AITutor.RecentConversation.v1";

        [Serializable]
        public sealed class SavedTurn
        {
            public string question;
            public string answer;
            public string source;
        }

        [Serializable]
        public sealed class SavedConversation
        {
            public string sessionId;
            public List<SavedTurn> turns = new List<SavedTurn>();
        }

        public static SavedConversation Load()
        {
            string raw = PlayerPrefs.GetString(StorageKey, string.Empty);
            if (string.IsNullOrWhiteSpace(raw))
                return new SavedConversation();

            try
            {
                SavedConversation data = JsonUtility.FromJson<SavedConversation>(raw);
                if (data == null)
                    return new SavedConversation();
                data.turns ??= new List<SavedTurn>();
                Trim(data.turns);
                return data;
            }
            catch (ArgumentException)
            {
                return new SavedConversation();
            }
        }

        public static void RecordQuestion(string sessionId, string question)
        {
            if (string.IsNullOrWhiteSpace(question))
                return;

            SavedConversation data = Load();
            if (!string.IsNullOrWhiteSpace(sessionId) && data.sessionId != sessionId)
            {
                data.sessionId = sessionId;
                data.turns.Clear();
            }

            data.turns.Add(new SavedTurn
            {
                question = question.Trim(),
                answer = string.Empty,
                source = string.Empty
            });
            Trim(data.turns);
            Save(data);
        }

        public static void RecordAnswer(string sessionId, string answer, string source)
        {
            if (string.IsNullOrWhiteSpace(answer))
                return;

            SavedConversation data = Load();
            if (!string.IsNullOrWhiteSpace(sessionId) && data.sessionId != sessionId)
            {
                data.sessionId = sessionId;
                data.turns.Clear();
            }

            if (data.turns.Count > 0)
            {
                SavedTurn latest = data.turns[data.turns.Count - 1];
                if (string.IsNullOrWhiteSpace(latest.answer))
                {
                    latest.answer = answer;
                    latest.source = source ?? string.Empty;
                    Save(data);
                    return;
                }
            }

            data.turns.Add(new SavedTurn
            {
                question = string.Empty,
                answer = answer,
                source = source ?? string.Empty
            });
            Trim(data.turns);
            Save(data);
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(StorageKey);
            PlayerPrefs.Save();
        }

        private static void Save(SavedConversation data)
        {
            PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        private static void Trim(List<SavedTurn> turns)
        {
            if (turns.Count <= MaxSavedQuestions)
                return;
            int excess = turns.Count - MaxSavedQuestions;
            turns.RemoveRange(0, excess);
        }
    }
}
