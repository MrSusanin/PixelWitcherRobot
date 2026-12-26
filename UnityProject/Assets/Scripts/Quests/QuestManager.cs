using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixelWitcher.Quests
{
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { get; private set; }

        [SerializeField] private List<Quest> allQuests = new();
        private readonly Dictionary<string, Quest> _byId = new();
        private readonly HashSet<string> _flags = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            foreach (var q in allQuests) _byId[q.questId] = q;
        }

        public Quest Get(string id) => _byId.TryGetValue(id, out var q) ? q : null;

        public void StartQuest(string id)
        {
            var q = Get(id);
            if (q == null || q.state != QuestState.Inactive) return;
            q.state = QuestState.Active;
            Debug.Log($"Quest started: {q.title}");
        }

        public void AdvanceObjective(string questId, string objectiveId, int amount = 1)
        {
            var q = Get(questId);
            if (q == null || q.state != QuestState.Active) return;
            var obj = q.objectives.Find(o => o.objectiveId == objectiveId);
            if (obj == null) return;
            obj.currentCount = Mathf.Min(obj.targetCount, obj.currentCount + amount);
            if (q.objectives.All(o => o.IsDone)) CompleteQuest(questId);
        }

        public void CompleteQuest(string id)
        {
            var q = Get(id);
            if (q == null || q.state != QuestState.Active) return;
            q.state = QuestState.Completed;
            foreach (var f in q.flagsSetOnComplete) _flags.Add(f);
            Debug.Log($"Quest completed: {q.title}");
        }

        public bool HasFlag(string flag) => _flags.Contains(flag);

        public void SetFlag(string flag) => _flags.Add(flag);
    }
}