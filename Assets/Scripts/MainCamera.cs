using UnityEngine;

public class MainCamera : MonoBehaviour
    {

    [SerializeField] private bool smoothCamera = true;
    [SerializeField] private bool lockVerticalAxis = false;
    [SerializeField] private bool lockCameraSize = false;
    [SerializeField] private float cameraSize = 5f;
    [SerializeField] private float _cameraHeight = 0.6f;

    private Transform player;

    private void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Transform>();
    }

    private void Update()
    {
        Camera.main.orthographicSize = lockCameraSize ? 5f : cameraSize;

        float playerDistanceY = Camera.main.orthographicSize * _cameraHeight;
        float smoothSpeed = 5.0f;

        Vector3 desiredPosition = new Vector3(player.position.x, lockVerticalAxis ? playerDistanceY : player.position.y + playerDistanceY, -10f);
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.position = smoothCamera ? smoothedPosition : desiredPosition;
    }
}
