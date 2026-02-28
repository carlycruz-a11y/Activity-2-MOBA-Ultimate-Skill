using UnityEngine;

public class Countdowntimer : MonoBehaviour
{
    public float timer = 5f;
    public float explosionRadius = 5f;
    public float explosionForce = 700f;
    public GameObject explosionEffectPrefab; 
    private bool hasExploded = false;
    public Camera bombCamera; 

    void Start()
    {
        Invoke("Explode", timer);
    }

    void Update()
    {
        if (!hasExploded && Input.GetKeyDown(KeyCode.Return))
        {
            Explode();
        }
    }

    void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider col in colliders)
        {
            Rigidbody rb = col.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }
        }
        

        Destroy(gameObject);
    }
}