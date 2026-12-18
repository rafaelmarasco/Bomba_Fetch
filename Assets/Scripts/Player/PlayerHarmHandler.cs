using UnityEngine;
using System.Collections;

public class PlayerHarmHandler : MonoBehaviour
{
    private Player player;
    private Ragdoll ragdoll;
    private PropPickupHandler propPickupHandler;
    private PlayerPushHandler playerPushHandler;
    private PlayerEventManager playerEventManager;

    private Rigidbody HipsRb => player.HipsRb;
    private Rigidbody playerRb;

    public bool IsOnFire { get; private set; } = false;
    private bool isOnFireSequence = false;
    private Vector3 initialRunTarget;
    private Vector3 dangerPos;

    [SerializeField] private float jumpTime;
    [SerializeField] private float onFireMoveSpeed;

    private float KnockedDownTime => player.PlayerClass.KnockedDownTime;

    public bool CanGetPushed { get; private set; } = true;

    private void Awake()
    {
        playerEventManager = GetComponent<PlayerEventManager>();
        propPickupHandler = GetComponent<PropPickupHandler>();
        playerPushHandler = GetComponent<PlayerPushHandler>();
        player = GetComponent<Player>();
        ragdoll = GetComponent<Ragdoll>();
        playerRb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        playerEventManager.OnEletrocuted += GetEletrocuted;
        playerEventManager.OnBurned += GetBurned;
    }
    private void OnDisable()
    {
        playerEventManager.OnEletrocuted -= GetEletrocuted;
        playerEventManager.OnBurned -= GetBurned;
    }
    private void FixedUpdate()
    {
        if (IsOnFire)
            RunOnFire();
    }
    private void GetEletrocuted(Vector3 flyDirection, Vector3 propFlyDirection, float flyForce)
    {
        ragdoll.EnableRagDoll(out Rigidbody heldItem);

        if (heldItem != null)
        {
            float propFlyForce = heldItem.gameObject.GetComponent<Prop>().ThrowForce;
            heldItem.AddForce(propFlyDirection * propFlyForce, ForceMode.Impulse);
        }

        HipsRb.AddForce(flyDirection * flyForce, ForceMode.Impulse);
        playerEventManager.KnockedDown(KnockedDownTime);
    }
    private void GetBurned(Vector3 jumpDirection, Vector3 runTarget, float jumpForce, float runningTime, Vector3 firePos)
    {
        dangerPos = firePos;

        if (isOnFireSequence)
            return;

        isOnFireSequence = true;
        StartCoroutine(OnFireSequence(jumpDirection, runTarget, jumpForce, runningTime));
    }
    private IEnumerator OnFireSequence(Vector3 jumpDirection, Vector3 runTarget, float jumpForce, float runningTime)
    {
        float stunTime = KnockedDownTime;
        this.initialRunTarget = runTarget;
        Vector3 directionToTarget = runTarget - playerRb.position;

        playerEventManager.StopInputingMovement(true);

        playerRb.linearVelocity = Vector3.zero;

        player.RotateOnMove(directionToTarget);
        playerRb.AddForce(jumpDirection * jumpForce, ForceMode.VelocityChange);

        if (propPickupHandler.HeldItem != null)
            playerPushHandler.Push();

        yield return new WaitForSeconds(jumpTime);

        playerRb.linearVelocity = new(0f, playerRb.linearVelocity.y, 0f);

        IsOnFire = true;

        yield return new WaitForSeconds(runningTime);

        IsOnFire = false;
        isOnFireSequence = false;
        playerEventManager.KnockedDown(stunTime);
    }
    private void RunOnFire()
    {
        Vector3 directionToTarget = initialRunTarget - playerRb.position;
        directionToTarget.y = 0f;

        float distanceFromTarget = directionToTarget.magnitude;

        if (distanceFromTarget <= .2f)
        {
            initialRunTarget = SelectRandonDirection();
            directionToTarget = initialRunTarget - playerRb.position;
            directionToTarget.y = 0f;
        }

        directionToTarget.Normalize();

        player.RotateOnMove(directionToTarget);
        playerRb.AddForce(directionToTarget * onFireMoveSpeed * 100, ForceMode.Force);
        //playerRb.MovePosition(playerRb.position + onFireMoveSpeed * Time.fixedDeltaTime * directionToTarget);
    }
    private Vector3 SelectRandonDirection()
    {
        Vector3 randonDirection;
        Vector3 directionToDanger = (dangerPos - playerRb.position).normalized;
        float dot;

        do
        {
            float randonAngle = Random.Range(0f, 360f);
            randonDirection = Quaternion.Euler(0f, randonAngle, 0f) * Vector3.forward;

            dot = Vector3.Dot(randonDirection, directionToDanger);
        } while (dot > -.4f);

        float randonDistance = Random.Range(3f, 5f);

        return playerRb.position + randonDirection * randonDistance;
    }
    public void StartKnockableCooldownTimer()
    {
        float duration = KnockedDownTime;
        Debug.Log($"Começou timer de {duration} cooldown");
        CanGetPushed = false;
        CancelInvoke(nameof(ResetKnockableColldown));
        Invoke(nameof(ResetKnockableColldown), duration);
    }
    private void ResetKnockableColldown() => CanGetPushed = true;
}
