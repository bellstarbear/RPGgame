using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 pivotOffset = new Vector3(0.85f, 1.55f, 0f);
    public float distance = 5.5f;
    public float mouseSensitivity = 2.2f;
    public float minPitch = -20f;
    public float maxPitch = 65f;
    public float smoothSpeed = 14f;

    [HideInInspector] public float yaw;
    private float pitch;

    private void Start()
    {
        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }

        Vector3 startEuler = transform.eulerAngles;
        yaw = startEuler.y;
        pitch = startEuler.x > 180f ? startEuler.x - 360f : startEuler.x;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        yaw += mouseX;
        pitch = Mathf.Clamp(pitch - mouseY, minPitch, maxPitch);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + rot * pivotOffset;
        Vector3 desiredPos = pivot - (rot * Vector3.forward * distance);

        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, smoothSpeed * Time.deltaTime);
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}