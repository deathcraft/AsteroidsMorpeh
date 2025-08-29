using UnityEngine;
public class InputManager : MonoBehaviour
{
    public GameObject spaceHint;
    
    private InputSystem_Actions input;
    
    private bool changedMoveInput = false;
    private float rotation;
    private float targetAcceleration;
    
    private IECSConnector ecsConnector;
    
    private void Update()
    {
        Respawn();
        ProcessPlayerInput();
    }
    
    public void SetConnector(IECSConnector connector)
    {
        ecsConnector = connector;
    }
    
    private void Start()
    {
        input = new InputSystem_Actions();
        input.Player.Enable();
    }
    
    private void Respawn()
    {
        if (!input.Player.Fire.WasPressedThisFrame())
        {
            return;
        }
        
        if (ecsConnector.HasPlayer())
        {
            return;
        }
        
        Debug.Log("Respawning player...");
        ecsConnector.CreatePlayer();
        spaceHint.SetActive(false);
    }
    
    private void Shoot()
    {
        if (!input.Player.Fire.WasPressedThisFrame())
        {
            return;
        }
        
        ecsConnector.CreateBullet();
    }
    
    private void ProcessPlayerInput()
    {
        if (!ecsConnector.HasPlayer())
        {
            return;
        }
    
        Shoot();
        CheckMoveInput();
        
        if (changedMoveInput)
        {
            AddPlayerInput();
        }
    }
    private void CheckMoveInput()
    {
        var moveVector = input.Player.Move.ReadValue<Vector2>();
        
        // forward
        float acceleration = GameConfiguration.INSTANCE.playerAcceleration;
        targetAcceleration = moveVector.y > 0f ? acceleration : 0f;
        
        // tank
        float rotationSpeed = GameConfiguration.INSTANCE.playerRotationSpeed;
    
        if (moveVector.x != 0f)
        {
            float targetRotationSpeed = moveVector.x < 0 ? rotationSpeed : -rotationSpeed;
            float angleDelta = targetRotationSpeed * Time.deltaTime;
            rotation = ecsConnector.SetAngleDelta(angleDelta);
        }
        
         // TODO: optimize to only when changed
         changedMoveInput = true;
    }
    
    private void AddPlayerInput()
    {
        ecsConnector.UpdatePlayerInput(targetAcceleration, rotation);
    }
}
