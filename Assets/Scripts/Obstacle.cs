using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Obstacle : MonoBehaviour, IToggleable
{
    [SerializeField] private List<ButtonTutorial> btns;

    [SerializeField] private MonoBehaviour targetObjetc;
    private IToggleable toggleable;

    [SerializeField] private Interactable source;
    private Animator sourceAnimator;

    private bool isActive = false;

    private void Awake()
    {
        toggleable = targetObjetc as IToggleable;
        sourceAnimator = source.GetComponent<Animator>();
    }
    public bool Toggle()
    {
        bool allPressed = btns.All(btn => btn.IsPressed);
        if (allPressed == isActive) return false;

        isActive = allPressed;
        toggleable?.Toggle();
        return true;
    }
}
