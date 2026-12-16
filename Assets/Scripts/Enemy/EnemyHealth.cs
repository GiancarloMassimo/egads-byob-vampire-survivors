using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable, IDespawnNotifier
{
    [SerializeField] int maxHealth;
    [SerializeField] int scoreIncrement;   
    int health;

    public event Action<GameObject> OnDestroyRequested;

    void OnEnable()
    {
        health = maxHealth;
    }

    public void TakeDamage(int damage, Vector2 _)
    {
        health -= damage;
        if (health <= 0){
            OnDestroyRequested?.Invoke(gameObject);
            ScoreManager.instance.IncreaseScore(scoreIncrement);
        }
    }
}
