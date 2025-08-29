using Scellecs.Morpeh;
using UnityEngine;

public class CollisionSystem : ISystem {
    public World World { get; set; }

    private Filter units;
    private Filter asteroids;
    private Stash<PositionComponent> posStash;
    private Stash<LineRendererContainerComponent> lineStash;
    private Stash<AsteroidComponent> asteroidStash;

    public void OnAwake() {
        this.units = this.World.Filter
            .With<GameObjectComponent>()
            .With<PositionComponent>()
            .Without<AsteroidComponent>()
            .Build();
        this.asteroids = this.World.Filter
            .With<GameObjectComponent>()
            .With<AsteroidComponent>()
            .With<PositionComponent>()
            .With<LineRendererContainerComponent>()
            .Build();
        
        this.posStash = this.World.GetStash<PositionComponent>();
        this.lineStash = this.World.GetStash<LineRendererContainerComponent>();
        this.asteroidStash = this.World.GetStash<AsteroidComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var bullet in this.units) {
            ref var pos = ref posStash.Get(bullet);
            Vector3 unitPos = pos.position;
            
            foreach (Entity asteroid in asteroids)
            {
                ref LineRendererContainerComponent lineRendererContainerComponent = ref lineStash.Get(asteroid);
                LineRenderer lineRenderer = lineRendererContainerComponent.lineRenderer;
                if (lineRenderer.bounds.Contains(unitPos))
                {
                    ref var asteroidPosition = ref posStash.Get(asteroid);
                    ref var asteroidComp = ref asteroidStash.Get(asteroid);
                    Split(asteroidPosition.position, asteroidComp.size);
                    World.GetStash<DestroyComponent>().Add(bullet);
                    World.GetStash<DestroyComponent>().Add(asteroid);
                    break;
                }
            }
        }
    }
    private void Split(Vector3 position, float size)
    {
        var config = GameConfiguration.INSTANCE;
        
        var splitCoeff = config.asteroidSplitCoeff;
        if (size * splitCoeff > config.asteroidMinSize)
        {
            CreateAsteroid(position, size * splitCoeff);
            CreateAsteroid(position, size * splitCoeff);
        }
    }
    private void CreateAsteroid(Vector3 position, float size)
    {
        Entity asteroid = World.CreateEntity();
        asteroidStash.Add(asteroid, new AsteroidComponent() { size = size });
        posStash.Add(asteroid, new PositionComponent() { position = position });
    }

    public void Dispose() {
    }
}
