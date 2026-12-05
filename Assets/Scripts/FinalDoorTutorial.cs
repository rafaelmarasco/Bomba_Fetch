using System.Linq;
using UnityEngine;

public class FinalDoorTutorial : MonoBehaviour
{
    [SerializeField]
    private Porta doorToOpen;

    private TutorialLight[] lights;

    public bool canOpen { get; private set; } = false;

    private void Awake() => lights = GetComponentsInChildren<TutorialLight>();

    private void Start() => doorToOpen.Aberta = false;

    private void Update()
    {
        bool canOpen = lights.All(lgt => lgt.isOn);

        doorToOpen.Aberta = canOpen;
    }
}
