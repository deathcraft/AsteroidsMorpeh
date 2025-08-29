using Scellecs.Morpeh;
using UnityEngine;

public class BoostEffectSystem : ISystem {
    public World World { get; set; }

    private Filter filter;
    private Stash<BoostEffectComponent> boostStash;
    private Stash<AccelerationComponent> accStash;

    public void OnAwake() {
        this.filter = this.World.Filter.With<BoostEffectComponent>().With<AccelerationComponent>().Build();
        this.boostStash = this.World.GetStash<BoostEffectComponent>();
        this.accStash = this.World.GetStash<AccelerationComponent>();
    }

    public void OnUpdate(float deltaTime) {
        foreach (var entity in this.filter) {
            ref var boost = ref boostStash.Get(entity);
            ref var acc = ref accStash.Get(entity);
            boost.effect.enabled = acc.value > 0;
        }
    }
    
    public void Dispose() {
    }
}
