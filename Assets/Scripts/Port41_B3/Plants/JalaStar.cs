using System.Collections.Generic;
using UnityEngine;

public class JalaStar : Plant
{
    public List<Transform> shoots = new List<Transform>();
    private bool _hasExploded;

    protected override void Awake()
    {
        base.Awake();
        if (shoots.Count == 0)
        {
            for (int i = 1; i <= 5; i++)
            {
                Transform s = transform.Find($"Shoot{i}");
                if (s != null) shoots.Add(s);
            }
        }
    }

    protected override void Start()
    {
        base.Start();
        AttributeEvent();
    }

    public void AttributeEvent()
    {
        if (anim != null)
        {
            anim.SetTrigger("shake");
        }
        Invoke("DelayExplode", 1.0f);
    }

    private void DelayExplode()
    {
        DieEvent();
        base.Die();
    }

    public void DieEvent()
    {
        if (_hasExploded)
        {
            return;
        }
        _hasExploded = true;
        Board field = board != null ? board : Board.Instance;
        if (field == null) return;

        int damage = attackDamage;
        field.boardAction.CreateFireLine(thePlantRow, damage, fromType: thePlantType);
        int shotDamage = damage / 18;
        foreach (Transform muzzle in shoots)
        {
            if (muzzle == null) continue;

            Vector3 position = muzzle.position;
            for (int offset = -20; offset <= 20; offset += 10)
            {
                Quaternion rotation = Quaternion.Euler(muzzle.eulerAngles + Vector3.forward * offset);
                Vector2 direction = rotation * Vector3.right;
                GameObject shot = Port41BulletHelper.SpawnDirectionalBullet(position.x, position.y, thePlantRow,
                    direction, 146, shotDamage, 9f);
                if (shot == null || !shot.TryGetComponent<Bullet_fireStar>(out var star)) continue;

                star.transform.rotation = rotation;
                star.Damage = shotDamage;
                star.fromType = (MixData.PlantType)thePlantType;
                star.movingToCircle = false;
            }
        }
    }

    public override void Crashed()
    {
        DieEvent();
        base.Crashed();
    }

    public override void Die(int reason = 0)
    {
        DieEvent();
        base.Die(reason);
    }
}
