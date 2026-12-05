using UnityEngine;

[RequireComponent (typeof(BoxCollider))]
public class ButtonTutorial : MonoBehaviour
{
    [SerializeField]
    private Porta doorToOpen;

    [SerializeField]
    private Prop keyProp;

    private Animator animator;

    public bool IsPressed { get; private set; } = false;

    private const string IS_ON = "isOn";

    private void Start()
    {
        doorToOpen.Aberta = false;
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (IsPressed)
            doorToOpen.Aberta = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<Prop>(out _))
        {
            IsPressed = true;
            doorToOpen.Aberta = true;
            animator.SetBool(IS_ON, IsPressed);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent<Prop>(out _))
        {
            IsPressed = false;
            doorToOpen.Aberta = false;
            animator.SetBool(IS_ON, IsPressed);
        }
    }
}
