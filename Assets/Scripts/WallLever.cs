using UnityEngine;
using UnityEngine.InputSystem;

public class WallLever : Interactable
{
    [SerializeField] private Material lightOn;
    [SerializeField] private Material lightOff;

    [SerializeField] private MonoBehaviour targetObjetc;
    private IToggleable target;

    [SerializeField] private MeshRenderer lightMesh;

    public Animator animator;

    private bool isOn;

    public const string STATE = "state";

    protected override void Awake()
    {
        base.Awake();
        target = targetObjetc as IToggleable;
    }

    public override void Interact(InputAction.CallbackContext obj)
    {
        if (target.Toggle())
        {
            ToggleLight();
            animator.SetBool(STATE, isOn);
        }
    }

    public void ToggleLight() => SetLightState(!isOn);

    private void SetLightState(bool state)
    {
        isOn = state;
        lightMesh.sharedMaterial = state ? lightOn : lightOff;
    }
}
