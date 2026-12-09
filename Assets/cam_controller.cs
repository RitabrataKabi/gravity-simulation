using UnityEngine;

public class cam_controller : MonoBehaviour
{
    InputSystem_Actions controls;

    public float speed, sensitivity;

    private Vector3 movementVector;
    private Vector3 mouseDelta;
    private float verticalAxis;

    void Awake()
    {
        controls = new InputSystem_Actions();

        Cursor.lockState = CursorLockMode.Confined;
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void Update()
    {
        movementVector = controls.Player.Move.ReadValue<Vector2>();
        mouseDelta = controls.Player.Look.ReadValue<Vector2>();
        verticalAxis = controls.Player.VerticalAxis.ReadValue<float>();
    }

    void LateUpdate()
    {
        transform.position = transform.position + transform.forward * movementVector.y * speed + transform.right * movementVector.x * speed + transform.up * verticalAxis * speed;

        transform.rotation = Quaternion.Euler(transform.eulerAngles + new Vector3(-mouseDelta.y, mouseDelta.x, 0) * sensitivity);
    }
}
