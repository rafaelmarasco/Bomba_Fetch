using UnityEngine;
using UnityEngine.InputSystem;

public interface IUsable
{
    public abstract void Use();

    void StopUsing() { }
}

public interface IPickable //Provavelmente desnecessario mas vou deixar aqui sla
{
    public abstract void Pickup();

    public abstract void Drop();
}
public interface IHeldTool : IUsable, IPickable { }
public interface ICanvasTool : IHeldTool
{
    public abstract void DisableCanvas();
}

public interface IHideable
{
    public bool IsHidden { get; }
    public abstract void Hide(GameObject atLocal);
    public abstract void Reveal();
}

public abstract class Interactable : MonoBehaviour
{
    private InteractArea interactArea;

    protected virtual void Awake() => interactArea = GetComponentInChildren<InteractArea>();

    private void OnEnable()
    {
        interactArea.OnReadyToInteract += ReadyToInteract;
        interactArea.OnNotInRangeToInteract += NotInRangeToInteract;
    }

    public void ReadyToInteract(PlayerInput input) { input.actions["Interact"].performed += Interact; }

    public void NotInRangeToInteract(PlayerInput input) { input.actions["Interact"].performed -= Interact; }

    public abstract void Interact(InputAction.CallbackContext obj);

    private void OnDisable()
    {
        interactArea.OnReadyToInteract -= ReadyToInteract;
        interactArea.OnNotInRangeToInteract -= NotInRangeToInteract;
    }
}

public interface IToggleable
{
    public bool Toggle();
}