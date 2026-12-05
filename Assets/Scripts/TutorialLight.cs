using UnityEngine;

public class TutorialLight : MonoBehaviour, IToggleable
{
    [SerializeField] private Material lightOn;
    [SerializeField] private Material lightOff;

    private MeshRenderer lightMesh;

    public bool isOn;

    private void Awake() => lightMesh = GetComponent<MeshRenderer>();
    private void Start() => lightMesh.material = lightOff;
    public bool Toggle() => ToggleLight(!isOn);
    private bool ToggleLight(bool state)
    {
        isOn = state;
        lightMesh.sharedMaterial = state ? lightOn : lightOff;
        return state;
    }
}
