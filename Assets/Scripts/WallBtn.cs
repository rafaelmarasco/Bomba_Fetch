using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class WallBtn : Interactable
{
    [SerializeField] private Material lightOn;
    [SerializeField] private Material lightOff;

    [SerializeField] private MeshRenderer btnMesh;

    [SerializeField] private List<Prop> boxes;

    private Vector3[] initPositions;
    private Quaternion[] initRotations;

    protected override void Awake()
    {
        base.Awake();

        initPositions = new Vector3[boxes.Count];
        initRotations = new Quaternion[boxes.Count];
        for (int i = 0; i < boxes.Count; i++)
        {
            initPositions[i] = boxes[i].transform.position;
            initRotations[i] = boxes[i].transform.rotation;
        }
    }

    public override void Interact(InputAction.CallbackContext obj) => ResetPositions();

    private void ResetPositions()
    {
        for (int i = 0; i < boxes.Count; i++)
        {
            var box = boxes[i];

            if (box.TryGetComponent(out Rigidbody rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.position = new (initPositions[i].x, 1f, initPositions[i].z);
                rb.rotation = initRotations[i];
            }
            else
            {
                box.transform.SetPositionAndRotation(initPositions[i], initRotations[i]);
            }
        }
    }
}