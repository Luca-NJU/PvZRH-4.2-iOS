using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Render the registered in-game portraits without starting combat prefab scripts.
public static class Port41MaLiangVisionPortraits
{
    private const int Size = 160;

    public static void Export()
    {
        try
        {
            string output = Environment.GetEnvironmentVariable("PORT41_VISION_PORTRAITS");
            if (string.IsNullOrWhiteSpace(output))
                throw new InvalidOperationException("Set PORT41_VISION_PORTRAITS to the portrait output directory.");
            Directory.CreateDirectory(output);
            typeof(GameAPP).GetMethod("LoadResources", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
            Port41ContentBootstrap.ForceRegisterInEditorOrTests();
            WritePortraits(output);
            EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }

    private static void WritePortraits(string output)
    {
        const int renderLayer = 31;
        var stage = new GameObject("MaLiang portrait rendering");
        var camera = stage.AddComponent<Camera>();
        camera.enabled = false;
        camera.orthographic = true;
        camera.aspect = 1;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.clear;
        camera.cullingMask = 1 << renderLayer;
        stage.transform.position = new Vector3(0, 0, -10);
        var subject = new GameObject("MaLiang portrait", typeof(SpriteRenderer)) { layer = renderLayer };
        var renderer = subject.GetComponent<SpriteRenderer>();
        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
        var material = new Material(shader);
        renderer.sharedMaterial = material;
        var target = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32);
        var pixels = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        var previous = RenderTexture.active;
        var entries = new List<string>();
        var plantIds = GameAPP.plantPrefab.GetRegisteredIds().Where(id => id >= 0).ToArray();
        var zombieIds = GameAPP.zombiePrefab.GetRegisteredIds().Where(id => id >= 0).ToArray();
        var unresolved = new List<string>();
        try
        {
            if (!target.Create()) throw new InvalidOperationException("Metal portrait framebuffer creation failed.");
            camera.targetTexture = target;
            foreach (var id in plantIds)
            {
                var sprite = FindPlantSprite(GameAPP.prePlantPrefab[id]) ?? FindPlantSprite(GameAPP.plantPrefab[id]);
                WriteEntry(0, id, sprite);
            }
            foreach (var id in zombieIds)
            {
                // Stock named portraits preserve iconic cone/bucket helmet silhouettes.
                string name = Enum.GetName(typeof(ZombieType), id);
                var sprite = name != null ? Resources.Load<Sprite>("zombieimage/" + name) : null;
                if (!HasGeometry(sprite))
                    sprite = ZombiePreview.FindPortrait(GameAPP.preZombiePrefab[id])?.sprite
                        ?? ZombiePreview.FindPortrait(GameAPP.zombiePrefab[id])?.sprite;
                WriteEntry(1, id, sprite);
            }
            File.WriteAllLines(Path.Combine(output, "portraits.tsv"), entries);
            File.WriteAllLines(Path.Combine(output, "unresolved.tsv"), unresolved);
            int plantCount = entries.Count(line => line.StartsWith("0\t", StringComparison.Ordinal));
            Debug.Log($"[E24 PORTRAITS] {plantCount}/{plantIds.Length} plants and {entries.Count - plantCount}/{zombieIds.Length} zombies rendered to {output}.");
            // The shipped Voodoo Doll entry has a clear 4×4 portrait and a
            // Shadow-only battle prefab. Neither represents the unit's appearance.
            var unexpected = unresolved.Where(line => !line.StartsWith("1\t247\t", StringComparison.Ordinal)).ToArray();
            if (unexpected.Length != 0)
                throw new InvalidOperationException("Some registered portraits have no renderable asset: " + string.Join(", ", unexpected));
            if (unresolved.Count != 0) Debug.LogWarning("[E24 PORTRAITS] No artwork for registered zombie 247; its index entry was omitted.");
        }
        finally
        {
            RenderTexture.active = previous;
            camera.targetTexture = null;
            target.Release();
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(pixels);
            Object.DestroyImmediate(material);
            Object.DestroyImmediate(subject);
            Object.DestroyImmediate(stage);
        }

        void WriteEntry(int kind, int id, Sprite sprite)
        {
            if (!HasGeometry(sprite))
            {
                unresolved.Add($"{kind}\t{id}\tmissing sprite");
                return;
            }
            renderer.sprite = sprite;
            var bounds = sprite.bounds;
            subject.transform.position = -bounds.center;
            camera.orthographicSize = Mathf.Max(bounds.size.x, bounds.size.y) * 0.53f;
            camera.Render();
            RenderTexture.active = target;
            pixels.ReadPixels(new Rect(0, 0, Size, Size), 0, 0, false);
            pixels.Apply(false);
            if (!pixels.GetPixels32().Any(pixel => pixel.a > 16))
            {
                unresolved.Add($"{kind}\t{id}\tempty render");
                return;
            }
            string file = $"{kind}-{id}.png";
            File.WriteAllBytes(Path.Combine(output, file), pixels.EncodeToPNG());
            entries.Add($"{kind}\t{id}\t{file}");
        }
    }

    private static bool HasGeometry(Sprite sprite) => sprite != null && sprite.bounds.size.x > 0f && sprite.bounds.size.y > 0f;

    private static Sprite FindPlantSprite(GameObject prefab)
    {
        if (prefab == null) return null;
        return prefab.GetComponentsInChildren<SpriteRenderer>(true)
            .FirstOrDefault(part => HasGeometry(part.sprite)
                && !part.name.Contains("Shadow") && !part.name.Contains("shadow")
                && !part.sprite.name.Contains("Shadow") && !part.sprite.name.Contains("shadow"))?.sprite;
    }
}
