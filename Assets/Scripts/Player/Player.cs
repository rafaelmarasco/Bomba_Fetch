using UnityEngine;
public class Player : MonoBehaviour
{
    [SerializeField] private PlayerClass playerClass;
    public PlayerClass PlayerClass => playerClass;

    private PlayerMovement playerMovement;
    private PropPickupHandler pickupHandler;
    private PlayerEventManager playerEventManager;

    [SerializeField] private Animator animator;

    private Rigidbody playerRb;

    [SerializeField] private Rigidbody hipsRb;
    public Rigidbody HipsRb => hipsRb;

    private Vector3 rawInput;
    public Vector3 MoveDir { get; private set; }
    public Vector3 LastMoveDir { get; private set; } = Vector3.forward;

    public bool IsMoving => playerRb.linearVelocity.sqrMagnitude > 1.5;
    //public bool IsMoving => playerRb.linearVelocity != Vector3.zero;

    private bool stopMoving;

    [SerializeField] private float rotationSpeed;

    private float MoveSpeed => playerClass.MoveSpeed;

    private void OnEnable() => playerEventManager.OnStopedMoving += StopMoving;
    private void OnDisable() => playerEventManager.OnStopedMoving -= StopMoving;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        playerMovement = GetComponent<PlayerMovement>();
        pickupHandler = GetComponent<PropPickupHandler>();
        playerEventManager = GetComponent<PlayerEventManager>();
    }
    private void FixedUpdate()
    {
        if (!stopMoving)
        {
            ReadInput();
            RotateOnMove(rawInput);
            BasicMove();
        }
    }
    private void Update() => LastMoveDir = MoveDir != Vector3.zero ? MoveDir : LastMoveDir;
    private void ReadInput()
    {
        Vector2 playerInput = playerMovement.GetMovementVectorNormalized();
        rawInput = new Vector3(playerInput.x, 0f, playerInput.y);
    }
    private void BasicMove()
    {
        MoveDir = rawInput;
        Vector3 walkingForce = MoveDir * MoveSpeed;

        if (pickupHandler.HasItem)
        {
            float speedModifier = playerClass.GetCarrySpeedModifier(pickupHandler.HeldItem);
            walkingForce *= speedModifier;
        }

        playerRb.AddForce(walkingForce, ForceMode.Force);

    }
    public void RotateOnMove(Vector3 input)
    {
        if (input == Vector3.zero)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(input, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }
    private void StopMoving(bool stopMoving) => this.stopMoving = stopMoving;
}
