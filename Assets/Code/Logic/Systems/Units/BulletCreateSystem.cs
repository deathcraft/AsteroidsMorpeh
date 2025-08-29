using Scellecs.Morpeh;
using UnityEngine;

public class BulletCreateSystem : ISystem {
    public World World { get; set; }

    private Filter bulletFilter;
    private Filter playerFilter;
    private Stash<GameObjectComponent> gameObjectStash;

    public void OnAwake() {
        this.bulletFilter = this.World.Filter
            .With<BulletComponent>()
            .Without<GameAssetComponent>().Build();
        
        this.playerFilter = this.World.Filter
            .With<PlayerComponent>()
            .With<GameObjectComponent>().Build();
        
        this.gameObjectStash = this.World.GetStash<GameObjectComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.bulletFilter) {
            var config = GameConfiguration.INSTANCE;

            Entity player = playerFilter.First();
            var playerTransform = gameObjectStash.Get(player).gameObject.transform;
            Vector3 playerDirection = playerTransform.TransformDirection(Vector3.up);
            
            World.GetStash<GameAssetComponent>().Add(entity, new GameAssetComponent() { path = config.bulletPath });
            World.GetStash<GameSpeedComponent>().Add(entity, new GameSpeedComponent() { speed = config.bulletSpeed * playerDirection, maxSpeed = config.bulletSpeed });
            World.GetStash<PositionComponent>().Add(entity, new PositionComponent() { position = playerTransform.position + playerDirection * 0.5f });
            World.GetStash<RotationComponent>().Add(entity, new RotationComponent() { angle = playerTransform.rotation.eulerAngles.z });
            World.GetStash<AccelerationComponent>().Add(entity);
        }
    }
    
    public void Dispose() {
    }
}
