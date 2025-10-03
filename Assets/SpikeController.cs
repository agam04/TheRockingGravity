using System;
using System.Collections;
using UnityEngine;

public class SpikeController : MonoBehaviour
{
    [Header("Combat Settings")] public float playerDamage = 50f;
    public LayerMask playerLayerMask = 1;

    [Header("Rock Damage Settings")] public float minRockVelocityToDie = 1.5f; // Minimum rock velocity to kill enemy

    [Header("Visual Settings")] 
    public Color normalColor = Color.darkGray;
    public Color alertColor = Color.yellow;
    private readonly float damageInterval = 1f;
    private bool isDead;
    private bool isPlayerNearby;
    private float lastDamageTime;

    private SpriteRenderer[] spriteRenderers;


    private void Start()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        foreach (var sprite in spriteRenderers) sprite.color = normalColor;

        Debug.Log("Enemy spawned - immune to gravity, vulnerable to falling rocks!");
    }

    private void Update()
    {
        if (isDead) return;
    }

   
    //ToDo: Detect Rock에 사용하기
    
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other) return;
        if(other.CompareTag("Player"))
        {
            DamagePlayer(other);

        }
        if (other.gameObject.CompareTag("Rock"))
        {
            var rb = other.gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true; // 물리 정지
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other) return;
        if(other.CompareTag("Player"))
        {
            DamagePlayer(other);
        }
    }

    private void DamagePlayer(Collider2D other)
    {        
        var playerHealth = other.gameObject.GetComponent<PlayerHealth>();
        if (!playerHealth) return;
        playerHealth.Die();
        lastDamageTime = Time.time;
        Debug.Log($"Enemy dealt {playerDamage} damage to adjacent player!");
    }
    

}