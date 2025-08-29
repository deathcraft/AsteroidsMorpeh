using Scellecs.Morpeh;
using UnityEngine;

public class WrapAroundSystem : ISystem {
    public World World { get; set; }

    private Filter filter;
    private Stash<PositionComponent> positionStash;

    public void OnAwake() {
        this.filter = this.World.Filter.With<PositionComponent>().Build();
        this.positionStash = this.World.GetStash<PositionComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.filter) {
            ref var positionComponent = ref positionStash.Get(entity);
            
            var mainCamera = Camera.main;
            Vector3 viewportPoint = mainCamera.WorldToViewportPoint(positionComponent.position);

            if (viewportPoint.x < 0)
            {
                viewportPoint.x = 1;
            } else if (viewportPoint.x > 1)
            {
                viewportPoint.x = 0;
            } else if (viewportPoint.y < 0)
            {
                viewportPoint.y = 1;
            } else if (viewportPoint.y > 1)
            {
                viewportPoint.y = 0;
            }

            var newWorldPoint = mainCamera.ViewportToWorldPoint(viewportPoint);
            positionComponent.position = newWorldPoint;
        }
    }
    
    public void Dispose() {
    }
}
