using System;
using System.Collections.Generic;

namespace PixelWitcher.Dialogue
{
    [Serializable]
    public class DialogueNode
    {
        public string nodeId;
        public string speaker;
        [TextArea] public string text;
        public List<DialogueChoice> choices = new();
        public string nextNodeId; // if no choices
        public List<string> setFlags = new();
        public List<string> requiredFlags = new(); // node only shown if all present
    }

    [Serializable]
    public class DialogueChoice
    {
        public string text;
        public string nextNodeId;
        public List<string> setFlags = new();
        public List<string> requiredFlags = new();
    }
}