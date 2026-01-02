using UnityEngine;

public class HandHitbox : MonoBehaviour
{
    public float punchForce = 20f; // fuerza del golpe
    public bool active = false;    // si está ON/OFF

    private void OnTriggerEnter(Collider other)
    {
        if (!active) return;

        Rigidbody rb = other.GetComponent<Rigidbody>();

        if (rb != null && !rb.isKinematic)
        {
            Vector3 dir = other.transform.position - transform.position;
            dir.y = 0;
            dir.Normalize();

            rb.AddForce(dir * punchForce, ForceMode.Impulse);

            Debug.Log("Golpe con mano izquierda! Fuerza: " + punchForce);
        }
    }
}
