using System;
using Scellecs.Morpeh;
using UnityEngine;
public class GameCore : MonoBehaviour
{
    private void Awake()
    {
        var world = World.Create();
        GetComponent<InputManager>().SetConnector(new ECSConnector(world));
        
        world.UpdateByUnity = true;

        SystemsGroup systemsGroup = world.CreateSystemsGroup();
        systemsGroup.AddSystem(new PlayerCreateSystem());
        systemsGroup.AddSystem(new GameAssetCreationSystem());
        systemsGroup.AddSystem(new AccelerationSystem());
        systemsGroup.AddSystem(new BoostEffectSystem());
        systemsGroup.AddSystem(new ProcessInputSystem());
        systemsGroup.AddSystem(new RotationSystem());
        systemsGroup.AddSystem(new PositioningSystem());
        systemsGroup.AddSystem(new MovementSystem());
        systemsGroup.AddSystem(new WrapAroundSystem());
        systemsGroup.AddSystem(new BulletCreateSystem());
        systemsGroup.AddSystem(new AsteroidCreateSystem());
        systemsGroup.AddSystem(new CollisionSystem());
        systemsGroup.AddSystem(new DestroySystem());
        
        world.AddSystemsGroup(order: 0, systemsGroup);
    }
}

