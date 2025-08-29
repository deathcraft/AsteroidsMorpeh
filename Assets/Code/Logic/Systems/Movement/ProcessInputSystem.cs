using Scellecs.Morpeh;
using UnityEngine;

public class ProcessInputSystem : ISystem {
    public World World { get; set; }

    private Filter filter;
    private Stash<AccelerationComponent> accStash;
    private Stash<RotationComponent> rotStash;
    private Stash<InputComponent> inputStash;

    public void OnAwake() {
        this.filter = this.World.Filter.With<InputComponent>().Build();
        this.accStash = this.World.GetStash<AccelerationComponent>();
        this.rotStash = this.World.GetStash<RotationComponent>();
        this.inputStash = this.World.GetStash<InputComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.filter) {
            ref var rot = ref rotStash.Get(entity);
            ref var acc = ref accStash.Get(entity);
            ref var input = ref inputStash.Get(entity);

            rot.angle = input.angle;
            acc.value = input.acceleration;
            inputStash.Remove(entity);
        }
    }
    
    public void Dispose() {
    }
}
