using System;
using System.Collections.Generic;

namespace PixelWitcher.Quests
{
    [Serializable]
    public class Quest
    {
        public string questId;
        public string title;
        public string description;
        public QuestState state = QuestState.Inactive;
        public List<QuestObjective> objectives = new();
        public List<QuestReward> rewards = new();
        public List<string> flagsSetOnComplete = new(); // for delayed consequences
    }

    public enum QuestState { Inactive, Active, Completed, Failed }

    [Serializable]
    public class QuestObjective
    {
        public string objectiveId;
        public string description;
        public int targetCount = 1;
        public int currentCount = 0;
        public bool IsDone => currentCount >= targetCount;
    }

    [Serializable]
    public class QuestReward
    {
        public string itemId;
        public int amount = 1;
        public int experience = 0;
    }
}