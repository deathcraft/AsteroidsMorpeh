using Scellecs.Morpeh;
using UnityEngine;

public class PositioningSystem : ISystem {
    public World World { get; set; }

    private Filter filter;
    private Stash<GameObjectComponent> goStash;
    private Stash<PositionComponent> posStash;

    public void OnAwake() {
        this.filter = this.World.Filter.With<GameObjectComponent>().With<PositionComponent>().Build();
        this.goStash = this.World.GetStash<GameObjectComponent>();
        this.posStash = this.World.GetStash<PositionComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.filter) {
            ref var gameObjectComponent = ref goStash.Get(entity);
            ref var positionComponent = ref posStash.Get(entity);
            
            var transform = gameObjectComponent.gameObject.transform;
            transform.position = positionComponent.position;
        }
    }
    
    public void Dispose() {
    }
}
