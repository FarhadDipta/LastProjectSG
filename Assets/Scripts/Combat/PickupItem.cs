using System;
using UnityEngine;

public enum PickupType
{
    ExpOrb,
    Medkit
}

[RequireComponent(typeof(CircleCollider2D))]
public class PickupItem : MonoBehaviour
{
    [SerializeField] private PickupType pickupType = PickupType.ExpOrb;
    [SerializeField] private int value = 25;

    public static event Action<int> OnExpCollected;

    private Vector3 initialScale;

    private void Awake()
    {
        CircleCollider2D col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        initialScale = transform.localScale;
    }

    private void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * 5f) * 0.12f;
        transform.localScale = initialScale * pulse;
    }

    public void SetValue(int newValue)
    {
        value = newValue;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (pickupType == PickupType.ExpOrb)
        {
            OnExpCollected?.Invoke(value);
        }
        else if (pickupType == PickupType.Medkit)
        {
            if (other.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                playerHealth.Heal(value);
            }
        }

        Destroy(gameObject);
    }
}