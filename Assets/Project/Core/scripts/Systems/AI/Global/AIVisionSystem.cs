using Core.Global;
using Leopotam.Ecs;
using UnityEngine;
using Voody.UniLeo;
using Core.Character;
using Core.AI.Behavior;

namespace Core.AI
{
    internal class AIVisionSystem : IEcsRunSystem
    {
        private readonly EcsFilter<AIVisionComponent, TransformComponent>.Exclude<AIVisionDelayComponent> filter;
        public void Run()
        {
            foreach (var i in filter)
            {
                ref var vision = ref filter.Get1(i);
                ref var tr = ref filter.Get2(i);
                ref var entity = ref filter.GetEntity(i);

                if (vision.views == null) vision.views = new();
                if (vision.viewsAlive == null) vision.viewsAlive = new();

                vision.views.Clear();
                vision.viewsAlive.Clear();

                Collider[] colliders = Physics.OverlapSphere(tr.transformObject.position, 5);

                foreach (var collider in colliders)
                {
                    if (collider.gameObject != tr.transformObject.gameObject && collider.TryGetComponent(out EntityView entityView))
                    {
                        vision.views.Add(entityView);
                        if (entityView.entity.Has<AITag>() || entityView.entity.Has<PlayerTag>()) vision.viewsAlive.Add(entityView);
                    }
                }
                entity.Get<AIVisionDelayComponent>().timer = 0.5f;
            }
        }
    }
}
