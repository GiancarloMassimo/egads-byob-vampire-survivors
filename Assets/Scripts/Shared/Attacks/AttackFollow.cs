using UnityEngine;

public class AttackFollow : MonoBehaviour
{
    Transform target;
    Vector3 offset;

    public void Follow(Transform enemy)
    {
        target = enemy;
        offset = transform.position - enemy.position;
    }

    void OnDisable() => target = null;

    void LateUpdate()
    {
        if (target != null){
            transform.position = target.position + offset;
        }
    }
}
