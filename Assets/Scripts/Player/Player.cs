using TMPro;
using UnityEngine;
public class Player : MonoBehaviour
{
    [SerializeField] private PlayerClass playerClass; // tirar o campo serializado quando colocar a seleção no menu inicial!!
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

    public bool IsMoving => playerRb.linearVelocity.sqrMagnitude > 0.1;

    private bool invulnerable = false;
    private float invulnerableTime;

    private bool stopMoving;

    [SerializeField] private float rotationSpeed;

    public int CurrentHealth { get; private set; }
    private float MoveSpeed => playerClass.MoveSpeed;

    private void OnEnable() => playerEventManager.OnStopedMoving += StopMoving;
    private void OnDisable() => playerEventManager.OnStopedMoving -= StopMoving;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        playerMovement = GetComponent<PlayerMovement>();
        pickupHandler = GetComponent<PropPickupHandler>();
        playerEventManager = GetComponent<PlayerEventManager>();

        SetHealth();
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
    private void Update()
    {
        if (invulnerable)
        {
            if (Time.time >= invulnerableTime)
                invulnerable = false;
        }
        LastMoveDir = MoveDir != Vector3.zero ? MoveDir : LastMoveDir;
    }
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

    private void SetHealth() => CurrentHealth = playerClass.MaxHealth;

    public void TakeDamage(int d)
    {
        if (invulnerable) return;

        CurrentHealth -= d;
        Debug.Log($"Voce recebeu {d} de dano");
        invulnerable = true;
        invulnerableTime = Time.time + playerClass.IFrame;

        if (CurrentHealth <= 0)
            Debug.Log("vida zerada");
    }

}
