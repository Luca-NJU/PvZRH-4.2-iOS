using UnityEngine;

public class DoomTorch : TorchWood
{
    public Transform shoot;
    public Transform shoot2;
    private float _energy = 60f;
    private int _bulletHits;

    protected override void Start()
    {
        base.Start();
        UpdateChargeAnim();
    }

    protected override void Update()
    {
        base.Update();
        if (GameAPP.theGameStatus != 0) return;
        if (_energy > 0f)
        {
            _energy = Mathf.Max(0f, _energy - Time.deltaTime);
            UpdateChargeAnim();
        }
    }

    public void Charge(float timer)
    {
        _energy = Mathf.Min(600f, _energy + timer);
        UpdateChargeAnim();
        if (timer > 0f && anim != null && anim.runtimeAnimatorController != null)
            anim.SetTrigger("charge");
        Vector3 position = shadow != null ? shadow.transform.position : transform.position;
        position.y += 0.5f;
        CreateParticle.SetParticle(103, position, board?.VisualRow(thePlantRow) ?? thePlantRow);
    }

    private void UpdateChargeAnim()
    {
        if (anim != null && anim.runtimeAnimatorController != null)
            anim.SetBool("active", _energy > 0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (board == null || board != Board.Instance || !AdvancedTorchWood.TryGetBullet(collision, this, out var b)) return;

        _bulletHits++;
        if (_bulletHits >= 60 && _energy <= 0f)
        {
            _bulletHits = 0;
            Charge(60f);
        }
        if (b.theBulletType == 0 || b.theBulletType == 7)
        {
            if (GameAPP.bulletPrefab[25] != null && CreateBullet.Instance != null)
                board.YellowFirePea(b, this);
            if (_energy > 0f)
            {
                b.torchWood = gameObject;
                b.theBulletDamage += 30;
            }
        }
        else if (_energy >= 10f && (b.theBulletType == 123 || b.theBulletType == 23))
        {
            _energy -= 10f;
            UpdateChargeAnim();
            b.torchWood = gameObject;
            b.theBulletDamage *= 2;
        }
    }
}
