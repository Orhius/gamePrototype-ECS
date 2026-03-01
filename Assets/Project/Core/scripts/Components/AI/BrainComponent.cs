using Core.Services;
using System;
using System.Collections.Generic;

namespace Core.AI
{
    [Serializable]
    public struct BrainComponent
    {
        public List<ActionScorePair> actions;
        public IActionAIData currentAction;
    }

    public struct ActionScorePair
    {
        public int id;
        public float score; 
    }
}
