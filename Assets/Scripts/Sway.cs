using UnityEngine;
public class Sway : MonoBehaviour
{
    public float swayAmount = 0.05f;
    public float swaySpeed = 4f;

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.localPosition;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * swayAmount;
        float mouseY = Input.GetAxis("Mouse Y") * swayAmount;

        Vector3 targetPosition = new Vector3(initialPosition.x + mouseX, initialPosition.y + mouseY, initialPosition.z);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * swaySpeed);
    }
}

