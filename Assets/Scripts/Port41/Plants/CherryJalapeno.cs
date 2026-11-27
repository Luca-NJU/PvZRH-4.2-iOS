using UnityEngine;

public class CherryJalapeno : Plant
{
    public Transform shoot;
    public Transform shoot2;
    private bool _launched;
    private float _waitTimer = 1f;
    private readonly System.Collections.Generic.HashSet<int> _hitIds = new System.Collections.Generic.HashSet<int>();

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0) return;
        if (!_launched)
        {
            _waitTimer -= Time.deltaTime;
            if (_waitTimer <= 0f)
            {
                _launched = true;
                isAshy = true;
            }
        }
        else
        {
            transform.Translate(5f * Time.deltaTime * Vector3.right);
            if (transform.position.x > 10.5f)
            {
                Die();
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!_launched || !collision.CompareTag("Zombie")) return;
        if (collision.TryGetComponent<Zombie>(out var z) && z.theZombieRow == thePlantRow && !z.isMindControlled && z.theStatus != 1)
        {
            int id = z.GetInstanceID();
            if (_hitIds.Contains(id)) return;
            _hitIds.Add(id);
            z.TakeDamage(10, 300);
            z.SetJalaed();
            z.transform.Translate(0.4f, 0f, 0f);
            if (board != null && GameAPP.particlePrefab[14] != null)
            {
                GameObject fx = Object.Instantiate(GameAPP.particlePrefab[14], z.transform.position, Quaternion.identity, board.transform);
                if (fx.TryGetComponent<BombCherry>(out var bc))
                {
                    bc.bombRow = thePlantRow;
                    bc.bombType = 2;
                }
            }
            GameAPP.PlaySound(40, 0.4f);
        }
    }

    public override void TakeDamage(int damage)
    {
        // Immune while launching
    }

    public override void Crashed()
    {
        if (board != null)
        {
            Vector2 pos = shadow != null ? (Vector2)shadow.transform.position : (Vector2)transform.position;
            board.CreateExplode(pos, thePlantRow);
        }
        Die();
    }

    protected override void Start()
    {
        base.Start();
        GameAPP.PlaySound(40);
    }
}
