namespace Core.AI
{
    public struct BrainComponent
    {
        public BrainArchetype archetype;
        public BrainState state;
        public float thinkCooldown;
        public float thinkInterval;
    }

    public enum BrainArchetype
    {
        Animal
    }
    public enum BrainState
    {
        Idle,
        Thinking,
        Acting
    }
}
