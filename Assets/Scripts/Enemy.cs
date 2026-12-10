using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public float speed = 3;

    public int hp = 1;

    private int maxHp;

    private bool isPlayDamageAni = false;
    private bool isPlayDeathAni = false;

    public Sprite[] damageSprites;
    public float frameRate = 10;
    private float timer = 0;
    private int currentFrame = 0;

    public Sprite[] deathSprites;

    private SpriteRenderer spriteRenderer;
    private Sprite idleSprite;

    private Collider2D enemyCollider;

    public int score = 100;

    public AudioSource deathAudio;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyCollider = GetComponent<Collider2D>();
        idleSprite = spriteRenderer.sprite;
        maxHp = hp;
    }

    private void OnEnable()
    {
        StopAllCoroutines();
        hp = maxHp;
        isPlayDamageAni = false;
        isPlayDeathAni = false;
        timer = 0;
        currentFrame = 0;
        spriteRenderer.enabled = true;
        spriteRenderer.sprite = idleSprite;
        if(enemyCollider != null)
        {
            enemyCollider.enabled = true;
        }
        if(deathAudio != null)
        {
            deathAudio.Stop();
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        // spriteRenderer = GetComponent<SpriteRenderer>();
        // idleSprite = spriteRenderer.sprite;
    }

    // Update is called once per frame
    void Update()
    {
        MoveUpdate();

        PlayDamageAnimationUpdate();

        PlayDeathAnimationUpdate();

    }

    void MoveUpdate()
    {
        if(hp > 0)
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
        }

        if (transform.position.y < -5.5f)
        {
            // Destroy(this.gameObject);
            Despawn();
        }

    }

    private void PlayDamageAnimationUpdate()
    {
        if (!isPlayDamageAni){
            return;
        }

        timer += Time.deltaTime;
        if(timer > 1f/frameRate)
        {
            currentFrame++;
            timer -= 1f / frameRate;
        }
        if (currentFrame >= damageSprites.Length)
        {
            ResetIdleState();
        }
        else
        {
            spriteRenderer.sprite = damageSprites[currentFrame];
        }
    }

    private void PlayDeathAnimationUpdate()
    {
        if (!isPlayDeathAni){
            return;
        }

        timer += Time.deltaTime;
        if (timer > 1f / frameRate)
        {
            currentFrame++;
            timer -= 1f / frameRate;
        }
        if (currentFrame >= deathSprites.Length)
        {
            spriteRenderer.enabled = false;
            isPlayDeathAni = false;
            StartCoroutine(DespawnAfterDelay());
            // Destroy(this.gameObject, 5);
        }
        else
        {
            spriteRenderer.sprite = deathSprites[currentFrame];
        }
    }

    private IEnumerator DespawnAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        Despawn();
    }

    private void ResetIdleState()
    {
        isPlayDamageAni = false;
        spriteRenderer.sprite = idleSprite;
        timer = 0;
        currentFrame = 0;
    }

    void TakeDamage()
    {
        TakeDamage(1);
    }

    public void TakeDamage(int damage = 1)
    {
        if (hp <= 0) return;

        hp -= damage;

        if(hp <= 0)
        {
            //死亡处理
            Die();
        }
        else
        {
            //受伤处理
            ResetIdleState();
            isPlayDamageAni = true;
        }
    }

    private void Die()
    {
        ResetIdleState();
        isPlayDeathAni = true;

        if(enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        // GetComponent<Collider2D>().enabled = false;
        GameManager.Instance.AddScore(score);
        if(deathAudio != null)
        {
            deathAudio.Play();
        }
    }

    private void Despawn()
    {
        if(GameObjectPool.Instance != null)
        {
            GameObjectPool.Instance.Despawn(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

}
