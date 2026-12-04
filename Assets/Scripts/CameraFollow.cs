using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    private Vector3 offset;

    void Awake()
    {
        if (target == null)
        {
            Debug.LogError("Assign the player to Target in the Inspector.", this);
            enabled = false;
            return;
        }

        offset = transform.position - target.position;
    }

    void LateUpdate()
    {
        transform.position = target.position + offset;
    }
}
