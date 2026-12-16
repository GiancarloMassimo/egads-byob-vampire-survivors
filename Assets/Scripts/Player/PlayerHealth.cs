using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] int hp;
    [SerializeField] int maxHP;

    [SerializeField] float knockBackDuration;

    [SerializeField] Slider healthBarSlider;
    [SerializeField] TextMeshProUGUI healthText;

    [SerializeField] AudioClip[] hurtSounds;
    [SerializeField] GameObject deathScreen;

    bool isStunned;

    PlayerMovement playerMovement;
    Rigidbody2D rb;

    IEnumerator StunAndKnockback(Vector2 knockback, float duration)
    {
        isStunned = true;
        rb.linearVelocity = knockback;
        yield return new WaitForSeconds(duration);
        isStunned = false;
    }
    
    public void TakeDamage(int damage, Vector2 knockback = default)
    {
        if (isStunned) return;

        AudioManager.instance.PlayRandomSound(hurtSounds, 0.5f);
        
        hp -= damage;
        StartCoroutine(StunAndKnockback(knockback, knockBackDuration));
        if (hp <= 0){
            Time.timeScale = 0;
            deathScreen.SetActive(true);
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        healthBarSlider.value = hp / (float)maxHP;
        healthText.text = $"{hp}/{maxHP}";
        
        if (isStunned)
        {
            playerMovement.enabled = false;   
        }
        else
        {
            playerMovement.enabled = true;
        }
    }
}