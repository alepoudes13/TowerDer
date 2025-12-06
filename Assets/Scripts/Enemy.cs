using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyConfig enemyConfig;
    public Rigidbody2D rb;

    private int _hp;
    private GameManager _gm;

    private void Awake()
    {
        _gm = GameObject.Find("GameManager").GetComponent<GameManager>();
        _hp = enemyConfig.hp;
        rb.linearVelocity = Vector2.left * enemyConfig.speed;
    }

    public void Hurt(int damage)
    {
        _hp -= damage;
        if (_hp <= 0) {
            _gm.ChangeBalance(enemyConfig.gold);
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (_gm.gameOver)
           rb.linearVelocity = Vector2.zero;
    }
}
