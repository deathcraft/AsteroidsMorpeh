public interface IECSConnector
{
    bool HasPlayer();
    void CreatePlayer();
    void CreateBullet();
    float SetAngleDelta(float angleDelta);
    void UpdatePlayerInput(float targetAcceleration, float rotation);
}

