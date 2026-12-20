using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PlayerClass", menuName = "Game / Player Class")]
public class PlayerClass : ScriptableObject
{
    [System.Serializable]
    private struct CarrySpeedModifier
    {
        public Size propSize;
        public float multiplier;
    }

    [SerializeField]
    private int maxHealth;
    public int MaxHealth => maxHealth;

    [SerializeField]
    private float moveSpeed;
    public float MoveSpeed => moveSpeed;

    [SerializeField]
    private float iFrame;
    public float IFrame => iFrame;

    [SerializeField]
    private float knockedDownTime;
    public float KnockedDownTime => knockedDownTime;

    [SerializeField]
    private List<CarrySpeedModifier> carrySpeedModifiers;

    public float GetCarrySpeedModifier(GameObject prop)
    {
        if (!prop.TryGetComponent(out Prop propInfo)) return 1;

        Size size = propInfo.PropSize;

        foreach (var modifier in carrySpeedModifiers)
        {
            if (size == modifier.propSize)
                return modifier.multiplier;
        }

        return 1;
    }


}