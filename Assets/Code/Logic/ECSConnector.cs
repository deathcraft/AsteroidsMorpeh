using Scellecs.Morpeh;
public class ECSConnector : IECSConnector
{
    private World world;
    
    private readonly Filter playerFilter;
    private readonly Stash<PlayerComponent> playerStash;
    private readonly Stash<BulletComponent> bulletStash;
    private readonly Stash<RotationComponent> rotationStash;
    private readonly Stash<InputComponent> inputStash;

    public ECSConnector(World world)
    {
        this.world = world;
        playerFilter = world.Filter.With<PlayerComponent>().Build();
        playerStash = world.GetStash<PlayerComponent>();
        bulletStash = world.GetStash<BulletComponent>();
        rotationStash = world.GetStash<RotationComponent>();
        inputStash = world.GetStash<InputComponent>();
    }
    
    public bool HasPlayer()
    {
        return playerFilter.IsNotEmpty();
    }
    
    public void CreatePlayer()
    {
        Entity player = world.CreateEntity();
        playerStash.Add(player);
    }
    
    public void CreateBullet()
    {
        Entity bullet = world.CreateEntity();
        bulletStash.Add(bullet);
    }
    
    public float SetAngleDelta(float angleDelta)
    {
        Entity player = playerFilter.First();
        ref RotationComponent rotationComponent = ref rotationStash.Get(player);
        rotationComponent.angle += angleDelta;
        return rotationComponent.angle;
    }
    
    public void UpdatePlayerInput(float targetAcceleration, float rotation)
    {
        Entity player = playerFilter.First();
        if (inputStash.Has(player))
        {
            return;
        }
        
        ref InputComponent input = ref inputStash.Add(player);
        input.acceleration = targetAcceleration;
        input.angle = rotation;
    }
}

