using UnityEngine;

public class HypnoMine : Plant
{
    public Transform shoot;
    public Transform shoot2;
    private bool _armed;
    private bool _hypnoUsed;
    private float _flashInterval = 3f;
    private float _flashTime;

    protected override void Awake()
    {
        base.Awake();
        attributeCountdown = Random.Range(14f, 16f);
    }

    protected override void Update()
    {
        if (attributeCountdown <= 0f)
        {
            attributeCountdown = 0f;
            if (!_armed && anim != null)
            {
                anim.SetTrigger("rise");
            }
        }
        base.Update();
        if (_armed && anim != null)
        {
            _flashTime += Time.deltaTime;
            if (_flashTime > _flashInterval)
            {
                _flashTime = 0f;
                anim.Play("flash");
            }
        }
    }

    public void AnimStartRise()
    {
        GameAPP.PlaySound(48);
        isAshy = true;
        Invoke("AnimRiseOver", 1f);
        if (GameAPP.particlePrefab[9] != null && GameAPP.board != null)
        {
            Vector3 pos = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
            Object.Instantiate(GameAPP.particlePrefab[9], pos, Quaternion.identity).transform.SetParent(GameAPP.board.transform);
        }
    }

    public void AnimRiseOver()
    {
        _armed = true;
    }

    public virtual void AnimMeshed()
    {
        Invoke("DelayDie", 2f);
    }

    private void DelayDie()
    {
        Die();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!_armed || _hypnoUsed || board == null) return;
        if (!collision.CompareTag("Zombie")) return;
        if (collision.TryGetComponent<PolevaulterZombie>(out var pv) && pv.polevaulterStatus != 2) return;
        Zombie z = collision.GetComponent<Zombie>();
        if (z != null && z.theZombieRow == thePlantRow && z.theStatus != 1 && !z.isMindControlled)
        {
            BombEffect();
        }
    }

    protected virtual void BombEffect()
    {
        if (_hypnoUsed) return;
        _hypnoUsed = true;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1.5f);
        foreach (Collider2D col in hits)
        {
            if (col.CompareTag("Zombie") && col.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && !z.isMindControlled && z.theStatus != 1)
            {
                z.SetMindControl(true);
            }
        }
        if (GameAPP.particlePrefab[20] != null && GameAPP.board != null)
        {
            Object.Instantiate(GameAPP.particlePrefab[20], transform.position, Quaternion.identity, GameAPP.board.transform);
        }
        GameAPP.PlaySound(63);
        Die();
    }
}
