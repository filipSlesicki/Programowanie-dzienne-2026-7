using TMPro;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 positionOffset;
    [SerializeField] private float moveSpeed = 10;
    [SerializeField] private float smoothTime = 0.2f;
    private Vector3 velocity;

    [Range(0f, 1f)]
    public float t;

    void LateUpdate()
    {
        Vector3 targetPosition = player.position + positionOffset;
        //transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }

    private void OnDrawGizmos()
    {
        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 position = Vector3.Lerp(transform.position - positionOffset, player.position, t);
            Gizmos.DrawSphere(position, 0.2f);
            
        }
    }
}
