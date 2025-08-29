using Scellecs.Morpeh;
using UnityEngine;

public class MovementSystem : ISystem {
    public World World { get; set; }

    private Filter filter;
    private Stash<PositionComponent> posStash;
    private Stash<GameSpeedComponent> speedStash;

    public void OnAwake() {
        this.filter = this.World.Filter
            .With<PositionComponent>()
            .With<RotationComponent>()
            .With<GameSpeedComponent>()
            .With<GameObjectComponent>()
            .Build();
        this.posStash = this.World.GetStash<PositionComponent>();
        this.speedStash = this.World.GetStash<GameSpeedComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.filter) {
            ref var positionComponent = ref posStash.Get(entity);
            ref var speedComponent = ref speedStash.Get(entity);
            positionComponent.position += speedComponent.speed * deltaTime;
        }
    }
    
    public void Dispose() {
    }
}
