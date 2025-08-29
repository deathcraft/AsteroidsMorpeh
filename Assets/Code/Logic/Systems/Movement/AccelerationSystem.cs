using Scellecs.Morpeh;
using UnityEngine;
public class AccelerationSystem : ISystem
{
    public World World { get; set; }
    
    private Filter filter;
    private Stash<GameSpeedComponent> speedStash;
    private Stash<GameObjectComponent> gameObjectStash;
    private Stash<AccelerationComponent> accelerationStash;

    public void Dispose()
    {
        
    }
    public void OnAwake()
    {
        filter = this.World.Filter.With<AccelerationComponent>().With<GameObjectComponent>().With<GameSpeedComponent>().Build();
        speedStash = World.GetStash<GameSpeedComponent>();
        gameObjectStash = World.GetStash<GameObjectComponent>();
        accelerationStash = World.GetStash<AccelerationComponent>();
    }

    public void OnUpdate(float deltaTime)
    {
        foreach (var entity in this.filter)
        {
            ref GameSpeedComponent speedComponent = ref speedStash.Get(entity);
            ref GameObjectComponent gameObjectComponent = ref gameObjectStash.Get(entity);
            ref AccelerationComponent accelerationComponent = ref accelerationStash.Get(entity);
            
            Vector3 speed = speedComponent.speed;
            var maxValue = speedComponent.maxSpeed;
            Vector3 localDirection = Vector3.up;
            Vector3 direction = gameObjectComponent.gameObject.transform.TransformDirection(localDirection);
            Vector3 acc = direction * accelerationComponent.value; 
            Vector3 newSpeed = speed + acc * deltaTime;
            speedComponent.speed = Vector3.ClampMagnitude(newSpeed, maxValue);
            speedStash.Set(entity, in speedComponent);
            
            // Debug.Log($"Speed: {speedComponent.speed}, Acc: {accelerationComponent.value}");
        }
    }
}