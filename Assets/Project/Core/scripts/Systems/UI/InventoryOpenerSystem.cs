using Core.Character;
using Leopotam.Ecs;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class InventoryOpenerSystem : IEcsRunSystem
{
    private readonly EcsFilter<PlayerTag> playerFilter = null;

    private InputActions input = null;
    private ControllerUI ui = null;
    public void Run()
    {
        if (input.Player.Inventory.triggered)
        {
            foreach (var i in playerFilter)
            {
                ref var entity = ref playerFilter.GetEntity(i);
                entity.Get<InventoryEvent>();

                ui.CharacterMenuChangeState();
            }
        }
    }
}
