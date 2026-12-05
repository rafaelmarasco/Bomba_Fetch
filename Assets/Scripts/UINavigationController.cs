using UnityEngine;
using UnityEngine.InputSystem.UI;

public class UINavigationController : MonoBehaviour
{
    public static UINavigationController Instance { get; private set; }

    [SerializeField] private bool navegacaoAtivaAoIniciar = false;

    private InputSystemUIInputModule uiModule;
    private bool estadoDefinido;

    private InputSystemUIInputModule UiModule
    {
        get
        {
            if (uiModule == null)
                uiModule = FindFirstObjectByType<InputSystemUIInputModule>();
            return uiModule;
        }
    }

    private void Awake() => Instance = this;

    private void Start()
    {
        // só aplica o estado inicial se ninguém definiu antes
        if (!estadoDefinido) SetNavigation(navegacaoAtivaAoIniciar);
    }

    public void SetNavigation(bool ativa)
    {
        estadoDefinido = true;

        if (UiModule == null) return;

        if (ativa) UiModule.move.action.Enable();
        else UiModule.move.action.Disable();
    }
}