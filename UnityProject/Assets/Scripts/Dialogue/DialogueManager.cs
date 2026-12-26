using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using PixelWitcher.Quests;

namespace PixelWitcher.Dialogue
{
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        [SerializeField] private List<DialogueNode> nodes = new();
        private readonly Dictionary<string, DialogueNode> _byId = new();
        private DialogueNode _current;
        public DialogueNode Current => _current;
        public event System.Action<DialogueNode> OnNodeChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            foreach (var n in nodes) _byId[n.nodeId] = n;
        }

        public void StartDialogue(string startNodeId) => GoTo(startNodeId);

        private void GoTo(string id)
        {
            if (!_byId.TryGetValue(id, out var node)) { End(); return; }
            if (node.requiredFlags.Any(f => !QuestManager.Instance.HasFlag(f))) { End(); return; }
            _current = node;
            foreach (var f in node.setFlags) QuestManager.Instance.SetFlag(f);
            OnNodeChanged?.Invoke(node);
        }

        public void Choose(int index)
        {
            if (_current == null || index < 0 || index >= _current.choices.Count) return;
            var c = _current.choices[index];
            if (c.requiredFlags.Any(f => !QuestManager.Instance.HasFlag(f))) return;
            foreach (var f in c.setFlags) QuestManager.Instance.SetFlag(f);
            if (string.IsNullOrEmpty(c.nextNodeId)) End();
            else GoTo(c.nextNodeId);
        }

        public void Continue()
        {
            if (_current == null) return;
            if (_current.choices.Count > 0) return;
            if (string.IsNullOrEmpty(_current.nextNodeId)) End();
            else GoTo(_current.nextNodeId);
        }

        public void End() { _current = null; OnNodeChanged?.Invoke(null); }
    }
}