using UnityEngine;
using UnityEngine.InputSystem.UI;


public class Bomb : MonoBehaviour, ICanvasTool, IHideable
{
    private PlayerEventManager playerEventManager;
    private PlayerAnimator playerAnimator;
    private ItemGlow itemGlow;
    private Prop prop;

    [Header("Bomb Parts")]
    [SerializeField] private GameObject BombBody;
    [SerializeField] private GameObject Keyboard;

    private GameObject hidingPlace;

    [SerializeField] private Canvas bombCanvas;

    [SerializeField] private InputSystemUIInputModule uiModule;
    public bool IsBeingHeld { get; private set; }

    public bool IsHidden => hidingPlace != null;

    private void Start()
    {
        prop = GetComponent<Prop>();
        itemGlow = GetComponent<ItemGlow>();
    }


    public void Drop()
    {
        if (!IsBeingHeld) return;
        IsBeingHeld = false;

        bombCanvas.gameObject.SetActive(false);
        itemGlow.TurnOn();

        playerEventManager = null;
        playerAnimator = null;
        bombCanvas = null;
        IsBeingHeld = false;
    }

    public void Pickup()
    {
        itemGlow.TurnOff();

        playerEventManager = prop.PlayerInteracting.GetComponent<PlayerEventManager>();
        playerAnimator = prop.PlayerInteracting.GetComponentInChildren<PlayerAnimator>();
        bombCanvas = prop.PlayerInteracting.transform.Find("BombCanvas").GetComponent<Canvas>();
        IsBeingHeld = true;
    }

    public void Use()
    {
        if (bombCanvas.gameObject.activeInHierarchy)
            CloseMiniGame();
        else
            OpenMiniGame();
    }

    private void OpenMiniGame()
    {
        bombCanvas.gameObject.SetActive(true);
        playerEventManager.ToolInteracted(this.gameObject);


    }
    private void CloseMiniGame()
    {
        bombCanvas.gameObject.SetActive(false);
        prop.EnableReposition(this.prop.PlayerInteracting);
        playerAnimator.BringToolDown(this.gameObject);

    }

    public void DisableCanvas() => bombCanvas.gameObject.SetActive(false);

    public void Hide(GameObject hidingSpot)
    {
        BoxCollider collider = GetComponent<BoxCollider>();
        Rigidbody rb = GetComponent<Rigidbody>();
        hidingPlace = hidingSpot;

        rb.isKinematic = true;
        rb.useGravity = false;
        collider.isTrigger = true;

        transform.position = hidingSpot.GetComponent<Collider>().bounds.center;

        hidingPlace.GetComponent<Prop>().SetAsHiddingSpot(true, this);

        BombBody.SetActive(false);
        Keyboard.SetActive(false);
    }

    public void Reveal()
    {
        if (!IsHidden) return;

        itemGlow.TurnOn();

        BoxCollider collider = GetComponent<BoxCollider>();
        Rigidbody rb = GetComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = true;
        collider.isTrigger = false;

        hidingPlace.GetComponent<Prop>().SetAsHiddingSpot(false, this);

        hidingPlace = null;

        BombBody.SetActive(true);
        Keyboard.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == hidingPlace)
            Reveal();
    }

}
