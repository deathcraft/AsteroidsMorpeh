using Scellecs.Morpeh;
using UnityEngine;

public class DestroySystem : ISystem {
    public World World { get; set; }

    private Filter filter;
    private Stash<GameObjectComponent> goStash;

    public void OnAwake() {
        this.filter = this.World.Filter.With<GameObjectComponent>().With<DestroyComponent>().Build();
        this.goStash = this.World.GetStash<GameObjectComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.filter) {
            ref var gameObjectComponent = ref goStash.Get(entity);
            GameObject.Destroy(gameObjectComponent.gameObject);
            World.RemoveEntity(entity);
        }
    }
    
    public void Dispose() {
    }
}
