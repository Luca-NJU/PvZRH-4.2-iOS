using System.Collections.Generic;
using UnityEngine;

public class BigWallNut : Plant
{
    public int dmg = 1800;
    private readonly List<Zombie> damageZombies = new List<Zombie>();
    public bool ulti;
    public bool jala;
    private bool onCrash;

	private readonly List<GameObject> zombie = new List<GameObject>();

	protected override void Start()
	{
		GameAPP.PlaySound(53);
		anim.Play("Round");
	}

	protected override void FixedUpdate()
	{
		if (board == null || board.columnNum <= 0) return;

		int lastColumn = board.columnNum - 1;
		float lastX = board.SceneLayout?.WorldX(lastColumn) ?? -4.8f + lastColumn * 1.35f;
		if (transform.position.x > lastX + 2.35f + 1f)
		{
			enabled = false;
			if (TryGetComponent<Collider2D>(out var hitbox)) hitbox.enabled = false;
			Die();
		}
	}

	protected override void Update()
	{
		if (GameAPP.theGameStatus == 0 && attributeCountdown > 0f)
			attributeCountdown -= Time.deltaTime;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (!collision.TryGetComponent<Zombie>(out var component) || component.theZombieRow != thePlantRow || component.isMindControlled)
		{
			return;
		}
		foreach (GameObject item in zombie)
		{
			if (item == component.gameObject)
			{
				return;
			}
		}
		zombie.Add(component.gameObject);
		component.TakeDamage(10, 1800);
		GameAPP.PlaySound(Random.Range(54, 56));
		ScreenShake.TriggerShake(0.02f);
	}

	public override void Crashed()
	{
	}

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (onCrash || anim == null || collision == null) return;
        Vector3 delta = anim.deltaPosition;
        float dt = Time.deltaTime > 0f ? Time.deltaTime : Time.fixedDeltaTime;
        if (dt > 0f && delta.sqrMagnitude > 0f)
            transform.position += new Vector3(delta.x, delta.y, 0f) * (Time.fixedDeltaTime / dt);
        if (!collision.TryGetComponent<Zombie>(out var z) || z.theZombieRow != thePlantRow || z.isMindControlled || z.theStatus == 1)
            return;
        if (damageZombies.Contains(z)) return;
        damageZombies.Add(z);
        int hitDmg = ulti ? dmg * 2 : dmg;
        z.TakeDamage(10, hitDmg);
        if (jala) z.SetJalaed();
        GameAPP.PlaySound(Random.Range(54, 56));
        ScreenShake.TriggerShake(0.02f);
    }
}
