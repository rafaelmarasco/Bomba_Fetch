using UnityEngine;
public enum HazardType
{
    fire,
    eletricity,
}
public class Hazard : MonoBehaviour
{
    [SerializeField] private HazardType hazzardType;
    public HazardType Type => hazzardType;

    [Header("Eletricity Hazzard")]
    [SerializeField] private Vector3 flyDirection;
    [SerializeField] private Vector3 propFlyDirection;
    [SerializeField] private float flyForce;
    [SerializeField] private float cooldown;

    [Header("Fire Hazzard")]
    [SerializeField] private Transform onFireRunDirection;
    [SerializeField] private float jumpForce;
    [SerializeField] private float onFireTime;

    [Header("Hazzard Field")]
    [SerializeField] private float stunTime;
    [SerializeField] private int damage;

    public bool isOn;
    private Vector3 JumpDirection => (onFireRunDirection.position - transform.position).normalized + Vector3.up;

    public ItemGlow Glow { get; private set; }

    private void Start() => Glow = GetComponent<ItemGlow>();

    private void OnTriggerEnter(Collider other) => TryHarming(other);

    private void OnTriggerStay(Collider other) => TryHarming(other);

    private void TryToEletrocute(GameObject target, PlayerHarmHandler harmHandler, PlayerEventManager eventManager)
    {

        if (!target.GetComponentInParent<Player>() || !harmHandler.CanGetPushed) return;

        harmHandler.StartKnockableCooldownTimer();
        eventManager.Eletrocute(flyDirection, propFlyDirection, flyForce);
    }

    private void TrySetOnFire(GameObject target, PlayerEventManager eventManager)
    {
        if (!target.GetComponent<PlayerAnimator>()) return;

        eventManager.SetOnFire(JumpDirection, onFireRunDirection.position, jumpForce * 10, onFireTime, transform.position);
    }

    private void TryHarming(Collider other)
    {
        if (!isOn) return;

        PlayerHarmHandler playerHarmHandler = other.GetComponentInParent<PlayerHarmHandler>();
        if (playerHarmHandler == null) return;

        PlayerEventManager playerEventManager = other.GetComponentInParent<PlayerEventManager>();
        if (playerEventManager == null) return;

        Player target = other.GetComponentInParent<Player>();

        switch (hazzardType)
        {
            case HazardType.fire:
                if (playerHarmHandler.IsOnFire)
                    break;
                TrySetOnFire(other.gameObject, playerEventManager);
                break;

            case HazardType.eletricity:
                TryToEletrocute(other.gameObject, playerHarmHandler, playerEventManager);
                break;

            default:
                Debug.LogWarning("Hazzard Type not defined");
                break;
        }

        DealDamage(target);
    }

    private void DealDamage(Player target) => target.TakeDamage(damage);

    private void OnDrawGizmosSelected()
    {
        if (hazzardType == HazardType.fire)
        {
            Gizmos.color = Color.orangeRed;

            Gizmos.DrawLine(transform.position, onFireRunDirection.position);
        }
    }
}
