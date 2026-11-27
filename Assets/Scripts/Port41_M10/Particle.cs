using UnityEngine;

public class Particle : MonoBehaviour
{
    public ParticleType theParticleType;
    public Vector3 originalScale = Vector3.one;
    protected float existTimer;
    private ParticleSystem[] systems;
    public float maxTimer = 1.5f;

    protected virtual void Awake()
    {
        systems = GetComponentsInChildren<ParticleSystem>(true);
        originalScale = transform.localScale;
        if (TryGetComponent<ParticleSystem>(out var system))
        {
            var main = system.main;
            main.stopAction = ParticleSystemStopAction.Callback;
        }
    }

    public virtual void InitParticle()
    {
        existTimer = 0f;
        transform.localScale = originalScale;
    }

    public void SetSpeed(float value)
    {
        foreach (var ps in systems)
        {
            if (ps == null) continue;
            var main = ps.main;
            main.simulationSpeed = Mathf.Max(0.01f, value);
        }
    }

    public virtual void Die()
    {
        Destroy(gameObject);
    }

    private void OnParticleSystemStopped()
    {
        Die();
    }

    protected virtual void Update()
    {
        existTimer += Time.deltaTime;
        if (maxTimer > 0f && existTimer > maxTimer)
            Die();
    }
}
