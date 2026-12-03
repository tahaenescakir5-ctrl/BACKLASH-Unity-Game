using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BacklashCarController : MonoBehaviour
{
    [Header("Motor")]
    public float acceleration = 15f;
    public float reverseAcceleration = 7f;
    public float maxSpeed = 22f;

    [Header("Direksiyon")]
    public float steeringSpeed = 100f;
    public float grip = 5f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.mass = 1100f;
        rb.linearDamping = 0.12f;
        rb.angularDamping = 2.4f;

        rb.centerOfMass = new Vector3(0, -0.4f, 0);

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void FixedUpdate()
    {
        float gas = Input.GetAxis("Vertical");
        float steering = Input.GetAxis("Horizontal");

        Vector3 localVelocity =
            transform.InverseTransformDirection(rb.linearVelocity);

        float speed = localVelocity.z;

        // İleri gitme
        if (gas > 0 && speed < maxSpeed)
        {
            rb.AddForce(
                transform.forward * acceleration,
                ForceMode.Acceleration
            );
        }

        // Fren ve geri gitme
        if (gas < 0)
        {
            if (speed > 1)
            {
                rb.AddForce(
                    -transform.forward * 18f,
                    ForceMode.Acceleration
                );
            }
            else
            {
                rb.AddForce(
                    -transform.forward * reverseAcceleration,
                    ForceMode.Acceleration
                );
            }
        }

        // Direksiyon
        if (rb.linearVelocity.magnitude > 0.5f)
        {
            float direction = speed >= 0 ? 1f : -1f;

            rb.MoveRotation(
                rb.rotation * Quaternion.Euler(
                    0,
                    steering * steeringSpeed *
                    direction * Time.fixedDeltaTime,
                    0
                )
            );
        }

        // Yol tutuşu
        Vector3 sideways =
            transform.right * localVelocity.x;

        rb.AddForce(
            -sideways * grip,
            ForceMode.Acceleration
        );

        // El freni
        if (Input.GetKey(KeyCode.Space))
        {
            rb.linearVelocity *= 0.99f;
        }

        // Aracı sıfırlama
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetCar();
        }
    }

    void ResetCar()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.SetPositionAndRotation(
            startPosition + Vector3.up * 1.5f,
            startRotation
        );
    }
}
