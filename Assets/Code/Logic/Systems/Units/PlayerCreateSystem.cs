using Scellecs.Morpeh;
using UnityEngine;

public class PlayerCreateSystem : ISystem
{
    public World World { get; set; }

    private Filter initializeFilter;
    private Filter boosterFilter;

    public void OnAwake()
    {
        this.initializeFilter = this.World.Filter.With<PlayerComponent>().Without<GameAssetComponent>().Build();
        this.boosterFilter = this.World.Filter.With<PlayerComponent>().With<GameObjectComponent>().Without<BoostEffectComponent>().Build();
    }

    public void OnUpdate(float deltaTime)
    {
        InitializePlayer();
        InitializeBooster();
    }
    private void InitializeBooster()
    {
        foreach (var entity in this.boosterFilter)
        {
            ref GameObjectComponent gameObjectComponent = ref World.GetStash<GameObjectComponent>().Get(entity);
            GameObject linkedObj = gameObjectComponent.gameObject;
            var shipEffects = linkedObj.GetComponent<ShipEffects>();
            LineRenderer booster = shipEffects.booster;
            World.GetStash<BoostEffectComponent>().Add(entity, new BoostEffectComponent() { effect = booster });
        }
    }

    private void InitializePlayer()
    {
        foreach (var entity in this.initializeFilter)
        {
            var config = GameConfiguration.INSTANCE;
            World.GetStash<GameAssetComponent>().Add(entity, new GameAssetComponent() { path = config.playerAssetPath });
            World.GetStash<HealthComponent>().Add(entity, new HealthComponent() { value = config.playerInitialHealth });
            World.GetStash<GameSpeedComponent>().Add(entity, new GameSpeedComponent() { speed = Vector3.zero, maxSpeed = config.playerMaxSpeed });
            World.GetStash<PositionComponent>().Add(entity);
            World.GetStash<RotationComponent>().Add(entity);
            World.GetStash<AccelerationComponent>().Add(entity);
        }
    }

    public void Dispose()
    {
    }
}
