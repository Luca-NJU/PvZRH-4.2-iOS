using UnityEngine;

public class Solar : MonoBehaviour
{
    private ParticleSystem particleSystem2;
    private ParticleSystem particleSystem1;
    private float timer2;
    private float timer;
    private bool arrived;
    private Vector3 targetPosition;
    private Board board;
    public int damage;
    public float deathTime = 15f;
    public GameObject solarBomb;

    public static void SetDamage(int dmg)
    {
        var board = Board.Instance;
        if (board == null || board.over) return;
        foreach (var solar in board.GetComponentsInChildren<Solar>())
            solar.damage = Mathf.Max(solar.damage, dmg);
    }
    public static void SetDamage(Plant plant, int dmg)
    {
        if (dmg <= 0 && plant != null) dmg = Mathf.Max(200, plant.attackDamage * 5);
        SetDamage(dmg);
    }

    private void Awake()
    {
        board = GetComponentInParent<Board>();
        var systems = GetComponentsInChildren<ParticleSystem>(true);
        if (systems.Length > 0) particleSystem1 = systems[0];
        if (systems.Length > 1) particleSystem2 = systems[1];
        targetPosition = transform.position;
    }

    private void God()
    {
        int dmg = damage > 0 ? damage : 200;
        var zombies = Lawnf.GetAllZombies(board);
        foreach (var z in zombies)
        {
            if (z != null && z.theStatus != 1 && !z.isMindControlled)
                z.TakeDamage(0, dmg);
        }
        if (solarBomb != null)
        {
            var bomb = Instantiate(solarBomb, transform.position, Quaternion.identity, board != null ? board.transform : null);
            Destroy(bomb, 2f);
        }
    }

    private void Update()
    {
        if (board == null || board != Board.Instance || board.over || GameAPP.theGameStatus != 0) return;
        float dt = Time.deltaTime;
        if (!arrived)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, 5f * dt);
            if (Vector3.Distance(transform.position, targetPosition) <= 0.1f)
            {
                arrived = true;
                God();
            }
            return;
        }
        timer += dt;
        timer2 += dt;
        if (timer >= 0.5f)
        {
            timer = 0f;
            int dmg = Mathf.Max(50, damage > 0 ? damage : 200);
            foreach (var z in Lawnf.GetAllZombies(board))
                if (z != null && z.theStatus != 1 && !z.isMindControlled)
                    z.TakeDamage(0, dmg);
        }
        if (timer2 >= 1f)
        {
            timer2 = 0f;
            board?.GetSun(Lawnf.TravelUltimate(14) ? 50 : 25);
        }
        deathTime -= dt;
        if (deathTime <= 0f) Destroy(gameObject);
    }

    public void SetDamage()
    {
        if (board == null || board != Board.Instance || board.over) return;
        int plants = Lawnf.GetPlantCount(board);
        int baseDmg = Lawnf.TravelAdvanced(2012) ? 400 : 200;
        damage = Mathf.Max(damage, baseDmg + plants * 25);
        if (particleSystem1 != null && !particleSystem1.isPlaying) particleSystem1.Play();
        if (particleSystem2 != null && !particleSystem2.isPlaying) particleSystem2.Play();
    }
}



