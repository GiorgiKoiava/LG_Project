using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Enemy_Movement : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;

    public float attackDistance = 1f;
    public float attackCooldown = 1f;

    public Slider health;
    public GameObject Explousen;
    public GameObject xpPrefab;
    public Animator Enemyanim;

    Rigidbody2D rb;
    Vector2 direction;

    float nextAttackTime;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        player = GameObject.FindGameObjectWithTag("Player").transform;

        health.maxValue = 4;
        health.value = 4;
    }

    void Update()
    {
        float distance = Vector2.Distance(rb.position, player.position);

        direction = ((Vector2)player.position - rb.position).normalized;

        if (distance > attackDistance)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                Enemyanim.SetBool("EnemyRight", direction.x > 0);
                Enemyanim.SetBool("EnemyLeft", direction.x < 0);
                Enemyanim.SetBool("EnemyUp", false);
                Enemyanim.SetBool("EnemyDown", false);
            }
            else
            {
                Enemyanim.SetBool("EnemyRight", false);
                Enemyanim.SetBool("EnemyLeft", false);
                Enemyanim.SetBool("EnemyUp", direction.y > 0);
                Enemyanim.SetBool("EnemyDown", direction.y < 0);
            }

            Enemyanim.SetBool("AttackRight", false);
            Enemyanim.SetBool("AttackLeft", false);
            Enemyanim.SetBool("AttackUp", false);
            Enemyanim.SetBool("AttackDown", false);
        }
        else
        {
            Enemyanim.SetBool("EnemyRight", false);
            Enemyanim.SetBool("EnemyLeft", false);
            Enemyanim.SetBool("EnemyUp", false);
            Enemyanim.SetBool("EnemyDown", false);

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                Enemyanim.SetBool("AttackRight", direction.x > 0);
                Enemyanim.SetBool("AttackLeft", direction.x < 0);
                Enemyanim.SetBool("AttackUp", false);
                Enemyanim.SetBool("AttackDown", false);
            }
            else
            {
                Enemyanim.SetBool("AttackRight", false);
                Enemyanim.SetBool("AttackLeft", false);
                Enemyanim.SetBool("AttackUp", direction.y > 0);
                Enemyanim.SetBool("AttackDown", direction.y < 0);
            }

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    private void FixedUpdate()
    {
        if (Vector2.Distance(rb.position, player.position) > attackDistance)
        {
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GunBullet"))
        {
            StartCoroutine(SmoothDamage());
            Destroy(collision.gameObject);
        }
    }

    IEnumerator SmoothDamage()
    {
        float newValue = Mathf.Max(0, health.value - 1);

        while (health.value > newValue)
        {
            health.value = Mathf.MoveTowards(
                health.value,
                newValue,
                7f * Time.deltaTime
            );

            yield return null;
        }

        if (health.value <= 0)
        {
            int orbCount = Random.Range(1, 5);

            for (int i = 0; i < orbCount; i++)
            {
                Vector2 randomOffset = Random.insideUnitCircle * 0.5f;

                GameObject xp = Instantiate(
                    xpPrefab,
                    (Vector2)transform.position + randomOffset,
                    Quaternion.identity
                );

                Rigidbody2D xpRb = xp.GetComponent<Rigidbody2D>();

                if (xpRb != null)
                {
                    Vector2 randomDir = Random.insideUnitCircle.normalized;

                    xpRb.AddForce(
                        randomDir * Random.Range(1.5f, 3f),
                        ForceMode2D.Impulse
                    );
                }
            }

            Instantiate(Explousen, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}
