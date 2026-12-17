using UnityEngine;

[CreateAssetMenu (fileName = "PlayerClass", menuName = "Game / Player Class")]
public class PlayerClass : ScriptableObject
{
    [SerializeField]
    private int health;

    [SerializeField]
    public float moveSpeed;

    [SerializeField]
    private float knockedDownTime;
}