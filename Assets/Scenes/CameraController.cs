using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private string targetName = "cat";
    [SerializeField] private float yOffset = 0.0f;

    private Transform playerTransform;

    void Start()
    {
        GameObject player = GameObject.Find(targetName);
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning($"CameraController: 找不到名為 '{targetName}' 的物件，攝影機將不會跟隨。", this);
        }
    }

    void LateUpdate()
    {
        if (playerTransform == null) return;

        Vector3 currentPos = transform.position;
        transform.position = new Vector3(currentPos.x, playerTransform.position.y + yOffset, currentPos.z);
    }
}