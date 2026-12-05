using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PowerBox : Interactable
{
    [SerializeField] private List<Hazard> hazards;
    [SerializeField] private VFXAudio vfxAudio;

    public override void Interact(InputAction.CallbackContext obj) => ToggleHazards();
    private void ToggleHazards()
    {
        vfxAudio.PlayVFX();
        foreach (var hazard in hazards)
        {
            hazard.isOn = !hazard.isOn;
            if (hazard.isOn)
                hazard.Glow.TurnOn();
            else
                hazard.Glow.TurnOff();
        }
    }
    
}
