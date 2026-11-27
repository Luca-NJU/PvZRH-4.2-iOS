using System.Collections.Generic;
using PlantType = MixData.PlantType;
using BulletType = CreateBullet.BulletType;
using UnityEngine;

public class NutCannon : MonoBehaviour
{
    private readonly Queue<PlantType> magazine = new Queue<PlantType>();
    private float shootCooldown;

    public Transform cannonPos;
    public Transform shoot;
    public Transform wait;
    public bool auto;

    private NutCannon_bullet GetBullet(PlantType theSeedType)
    {
        var go = new GameObject($"NutCannonBullet_{(int)theSeedType}");
        if (cannonPos != null) go.transform.SetParent(cannonPos, false);
        go.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        var nb = go.AddComponent<NutCannon_bullet>();
        nb.thePlantType = theSeedType;
        return nb;
    }

    public void Shoot()
    {
        if (shootCooldown > 0f) return;
        shootCooldown = 0.35f;
        PlantType next = magazine.Count > 0 ? magazine.Dequeue() : PlantType.WallNut;
        var b = GetBullet(next);
        if (b != null)
        {
            b.transform.position = shoot != null ? shoot.position : transform.position;
            b.transform.localScale = Vector3.one;
        }
        if (CreateBullet.Instance != null)
        {
            Vector3 p = shoot != null ? shoot.position : transform.position;
            CreateBullet.Instance.SetBullet(p.x, p.y, 2, (int)BulletType.NormalTrack, 0);
        }
        magazine.Enqueue(next);
        GameAPP.PlaySound(3);
    }

    private void Start()
    {
        magazine.Clear();
        magazine.Enqueue(PlantType.WallNut);
        magazine.Enqueue(PlantType.TallNut);
        var next = GetBullet(PlantType.WallNut);
        if (next != null && wait != null)
        {
            next.transform.SetParent(wait, false);
            next.transform.localPosition = Vector3.zero;
            next.transform.localScale = Vector3.one * 0.7f;
        }
    }

    private void Update()
    {
        if (GameAPP.theGameStatus != 0) return;
        if (shootCooldown > 0f) shootCooldown -= Time.deltaTime;
        if (Camera.main != null && (Input.GetMouseButton(0) || auto))
        {
            Vector3 wp = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 dir = (Vector2)(wp - transform.position);
            if (dir.sqrMagnitude > 0.01f)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(angle, -60f, 60f));
            }
            if (Input.GetMouseButtonDown(0) || auto) Shoot();
        }
    }
}
