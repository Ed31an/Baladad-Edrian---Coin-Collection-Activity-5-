using UnityEngine;

public class CoinMinimalMotion : MonoBehaviour
{
    [Header("Minimal Vertical Float")]
    private float floatAmplitude = 0.1f; // Fixed at 0.1 as requested
    public float floatFrequency = 1.0f; 

    [Header("Subtle Looking (Left/Right)")]
    public float lookAngle = 20f;       // How many degrees to turn left/right
    public float lookSpeed = 1.5f;       // How fast it turns

    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        // 1. Up and Down Only
        float newY = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = startPosition + new Vector3(0, newY, 0);

        // 2. Turning Left and Right (Looking)
        // This oscillates the rotation between -lookAngle and +lookAngle
        float currentTurn = Mathf.Sin(Time.time * lookSpeed) * lookAngle;
        
        // Apply rotation only on the Y axis relative to the start
        transform.rotation = startRotation * Quaternion.Euler(0, currentTurn, 0);
    }
}