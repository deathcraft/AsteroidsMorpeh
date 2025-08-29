using Scellecs.Morpeh;
using UnityEngine;

public class GameAssetCreationSystem : ISystem {
    public World World { get; set; }

    private Filter filter;
    private Stash<GameObjectComponent> gameObjStash;
    private Stash<GameAssetComponent> gameAssetStash;

    public void OnAwake() {
        this.filter = this.World.Filter.With<GameAssetComponent>().Without<GameObjectComponent>().Build();
        this.gameObjStash = this.World.GetStash<GameObjectComponent>();
        this.gameAssetStash = this.World.GetStash<GameAssetComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.filter) {
            ref var asset = ref gameAssetStash.Get(entity);
            GameObject instance = Utils.InstantiateGameObject(asset.path);
            gameObjStash.Add(entity, new GameObjectComponent { gameObject = instance });
        }
    }
    
    public void Dispose() {
    }
}