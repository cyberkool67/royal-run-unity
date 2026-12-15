using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;

    const string playerString = "Player";

    void Update()
    {
        Renderer rend = GetComponentInChildren<Renderer>();

        if (rend != null)
        {
            transform.RotateAround(
                rend.bounds.center,
                Vector3.up,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerString))
        {
            OnPickup();
            Destroy(gameObject);
        }
    }

    protected abstract void OnPickup();
}