using UnityEngine;
using System;
using System.Collections;


public class Laser : MonoBehaviour, IDespawnNotifier, IDamagesLayers
{
    [SerializeField] float knockbackForce;
    [SerializeField] int damage;
    [SerializeField] int duration;
    [SerializeField] float distanceFromOrigin;
    [SerializeField] Transform target;

    public event Action<GameObject> OnDestroyRequested;

    LayerMask damageLayers;

    public void SetDamageLayers(LayerMask layers)
    {
        damageLayers = layers;
    }

    void OnEnable()
    {
        transform.position += transform.right * distanceFromOrigin;
    }
    
    void Update(){
        StartCoroutine(LaserRoutine());
    }

    IEnumerator LaserRoutine(){
        Vector2 dir = target.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        yield return new WaitForSeconds(duration);
        OnDestroyRequested?.Invoke(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!Utils.MatchesLayer(collision.gameObject.layer, damageLayers)) return;

        if (collision.TryGetComponent<IDamageable>(out var other))
        {
            other.TakeDamage(damage);
        }
    }

    void OnTriggerStay2D(Collider2D collision){
        if (collision.TryGetComponent<IDamageable>(out var other))
        {
            other.TakeDamage(damage);
        }
    }
}
