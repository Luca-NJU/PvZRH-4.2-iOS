using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    private static ParticleManager _instance;
    public static ParticleManager Instance
    {
        get
        {
            if (_instance == null && Board.Instance != null)
            {
                if (!Board.Instance.TryGetComponent<ParticleManager>(out _instance))
                    _instance = Board.Instance.gameObject.AddComponent<ParticleManager>();
            }
            return _instance;
        }
        set { _instance = value; }
    }

    private readonly Dictionary<ParticleType, Queue<Particle>> _pool = new Dictionary<ParticleType, Queue<Particle>>();
    private readonly List<Particle> _active = new List<Particle>();

    private void Awake()
    {
        _instance = this;
        _pool.Clear();
        _active.Clear();
        var board = Board.Instance;
        if (board != null && transform != board.transform && transform.parent != board.transform)
            transform.SetParent(board.transform, false);
    }

    private void GetParticle(Particle obj)
    {
        if (obj == null) return;
        obj.gameObject.SetActive(true);
        if (!_active.Contains(obj)) _active.Add(obj);
    }

    private void ReleaseParticle(Particle obj)
    {
        if (obj == null) return;
        _active.Remove(obj);
        obj.gameObject.SetActive(false);
        if (!_pool.TryGetValue(obj.theParticleType, out var q)) { q = new Queue<Particle>(); _pool[obj.theParticleType] = q; }
        q.Enqueue(obj);
    }

    private void DestoryParticle(Particle obj)
    {
        if (obj == null) return;
        _active.Remove(obj);
        Destroy(obj.gameObject);
    }

    public Particle SetParticle(ParticleType particleType, Vector2 position, int layerRow = 11, bool lim = true, float scale = 0f)
    {
        GameObject go = CreateParticle.SetParticle((int)particleType, new Vector3(position.x, position.y, 0f), Mathf.Clamp(layerRow, 0, 7), layerRow <= 7);
        if (go == null) return null;
        if (scale > 0f) go.transform.localScale = Vector3.one * scale;
        var p = go.GetComponent<Particle>();
        if (p == null) p = go.AddComponent<Particle>();
        p.theParticleType = particleType;
        return p;
    }

    public Particle SetParticle(int particleType, Vector2 position, int layerRow = 11, bool lim = true, float scale = 0f)
        => SetParticle((ParticleType)particleType, position, layerRow, lim, scale);
}
