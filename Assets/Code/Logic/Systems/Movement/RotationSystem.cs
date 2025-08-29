using Scellecs.Morpeh;
using UnityEngine;

public class RotationSystem : ISystem {
    public World World { get; set; }

    private Filter filter;
    private Stash<GameObjectComponent> goStash;
    private Stash<RotationComponent> rotStash;

    public void OnAwake() {
        this.filter = this.World.Filter.With<GameObjectComponent>().With<RotationComponent>().Build();
        this.goStash = this.World.GetStash<GameObjectComponent>();
        this.rotStash = this.World.GetStash<RotationComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.filter) {
            ref var gameObjectComponent = ref goStash.Get(entity);
            ref var rotationComponent = ref rotStash.Get(entity);
            
            var transform = gameObjectComponent.gameObject.transform;
            var transformRotation = transform.rotation.eulerAngles;
            transformRotation.z = rotationComponent.angle;
            transform.rotation = Quaternion.Euler(transformRotation);
        }
    }
    
    public void Dispose() {
    }
}
