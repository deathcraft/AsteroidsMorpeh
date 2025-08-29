using Scellecs.Morpeh;
using UnityEngine;

public class AsteroidCreateSystem : ISystem {
    public World World { get; set; }

    private Filter creationFilter;
    private Filter lineRendererFiler;
    private Stash<AsteroidComponent> asteroidStash;
    private Stash<PositionComponent> positionStash;

    public void OnAwake() {
        this.creationFilter = this.World.Filter.With<AsteroidComponent>().Without<GameAssetComponent>().Build();
        this.lineRendererFiler = this.World.Filter.With<AsteroidComponent>().With<GameObjectComponent>().Without<LineRendererContainerComponent>().Build();
        this.asteroidStash = this.World.GetStash<AsteroidComponent>();
        this.positionStash = this.World.GetStash<PositionComponent>();
        
        for (int i = 0; i < GameConfiguration.INSTANCE.asteroidNum; i++)
        {
            CreateAsteroid(Utils.RandomAsteroidSize(), Utils.RandomScreenPosition());
        }
    }
    
    private void CreateAsteroid(float size, Vector3 pos)
    {
        var asteroid = World.CreateEntity();
        asteroidStash.Add(asteroid, new AsteroidComponent() { size = size });
        positionStash.Add(asteroid, new PositionComponent() { position = pos });
    }
    

    public void OnUpdate(float deltaTime) {
        
        foreach (var entity in this.creationFilter)
        {
            var config = GameConfiguration.INSTANCE;
            
            var initialSpeed = Random.insideUnitSphere * config.asteroidSpeedCoeff;
            initialSpeed.z = 0;
            
            World.GetStash<GameAssetComponent>().Add(entity, new GameAssetComponent() { path = config.asteroidAssetPath });
            World.GetStash<GameSpeedComponent>().Add(entity, new GameSpeedComponent() { speed = initialSpeed, maxSpeed = 1f });
            World.GetStash<RotationComponent>().Add(entity);
            World.GetStash<AccelerationComponent>().Add(entity);
        }

        foreach (var entity in this.lineRendererFiler)
        {
            GameObjectComponent gameObjectComponent = World.GetStash<GameObjectComponent>().Get(entity);
            GameObject gameObject = gameObjectComponent.gameObject;
            var lineRenderer = gameObject.GetComponent<LineRenderer>();
            World.GetStash<LineRendererContainerComponent>().Add(entity, new LineRendererContainerComponent() { lineRenderer = lineRenderer });
            Utils.RandomizeLine(lineRenderer, asteroidStash.Get(entity).size);
        }
    }
    
    public void Dispose() {
    }
}
