using R3;

namespace Core.Character
{
    public struct HealthComponent
    {
        public float MaxHealth;
        public ReactiveProperty<float> currentHealth;

        public void Initialize()
        {
            currentHealth = new ReactiveProperty<float>(MaxHealth);
        }
    }
}
