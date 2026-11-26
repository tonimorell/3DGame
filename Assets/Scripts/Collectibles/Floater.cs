using UnityEngine;

/// <summary>
/// Makes the object float up and down with Mathf.PingPong (UF2 extension).
/// </summary>
public class Floater : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.25f;
    [SerializeField] private float frequency = 1f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float yOffset = Mathf.PingPong(Time.time * frequency, amplitude);
        transform.position = startPosition + new Vector3(0f, yOffset, 0f);
    }
}
