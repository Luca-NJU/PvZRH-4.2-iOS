using System.Linq;
using UnityEngine;

public class UltimateWinterCloud : MonoBehaviour
{
    public PlantStatus theStatus;
    private float lifetime = 10f;
    private float attackTimer;
    private bool melonSputter;

    public static void SetCloud(Vector3 pos, int row = 0)
    {
        CreateParticle.SetParticle((int)ParticleType.IceDoom, pos, Mathf.Clamp(row, 0, 5));
        var go = new GameObject("UltimateWinterCloud");
        go.transform.position = pos;
        go.AddComponent<UltimateWinterCloud>();
    }

    public static void SetCloud(bool melonSputter)
    {
        var go = new GameObject("UltimateWinterCloud");
        if (Board.Instance != null) go.transform.SetParent(Board.Instance.transform, true);
        go.transform.position = new Vector3(-1f, 0.5f, 0f);
        var cloud = go.AddComponent<UltimateWinterCloud>();
        cloud.melonSputter = melonSputter;
    }

    private void Awake()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
        if (Lawnf.TravelUltimate(1) || Lawnf.TravelAdvanced(1))
            lifetime = 15f;
        GameAPP.PlaySound(41);
    }

    private void Update()
    {
        if (GameAPP.theGameStatus != 0) return;
        lifetime -= Time.deltaTime;
        if (lifetime <= 0f) { Destroy(gameObject); return; }

        var target = Lawnf.GetAllZombies(Board.Instance).Where(z => z != null && z.theStatus != 1 && !z.isMindControlled).OrderBy(z => z.transform.position.x).FirstOrDefault();
        if (target != null)
        {
            Vector3 dest = new Vector3(target.transform.position.x, target.transform.position.y + 1.2f, 0f);
            transform.position = Vector3.MoveTowards(transform.position, dest, 3.5f * Time.deltaTime);
            attackTimer += Time.deltaTime;
            if (attackTimer >= 0.8f)
            {
                attackTimer = 0f;
                target.SetCold(3f);
                target.TakeDamage(0, melonSputter ? 120 : 60);
            }
        }
        else
        {
            transform.Translate(Vector3.right * (Time.deltaTime * 0.6f));
        }
    }
}
