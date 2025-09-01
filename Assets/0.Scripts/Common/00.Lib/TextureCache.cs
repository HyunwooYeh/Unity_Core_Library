using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TextureCache
{
    private class CacheEntry
    {
        public Texture2D Texture;
        public float LastUsed;
    }

    private static readonly Dictionary<string, CacheEntry> _cache = new Dictionary<string, CacheEntry>();

    /// <summary>
    /// Maximum number of textures that can be stored in the cache.
    /// Exceeding this value triggers removal of the least recently used textures.
    /// </summary>
    public static int MaxCacheSize { get; set; } = 100;

    public static Texture2D Load(string path)
    {
        if (string.IsNullOrEmpty(path))
            return null;

        if (_cache.TryGetValue(path, out var entry) && entry.Texture)
        {
            entry.LastUsed = Time.realtimeSinceStartup;
            return entry.Texture;
        }

        var texture = Resources.Load<Texture2D>(path);
        if (texture)
        {
            _cache[path] = new CacheEntry
            {
                Texture = texture,
                LastUsed = Time.realtimeSinceStartup
            };
            PruneCache();
        }

        return texture;
    }

    /// <summary>
    /// Removes textures that have not been used for more than <paramref name="maxIdleTime"/> seconds.
    /// </summary>
    public static void RemoveUnused(float maxIdleTime)
    {
        var now = Time.realtimeSinceStartup;
        var removeKeys = new List<string>();

        foreach (var pair in _cache)
        {
            if (now - pair.Value.LastUsed > maxIdleTime)
                removeKeys.Add(pair.Key);
        }

        foreach (var key in removeKeys)
        {
            var tex = _cache[key].Texture;
            _cache.Remove(key);
            if (tex)
                Resources.UnloadAsset(tex);
        }

        if (removeKeys.Count > 0)
            Resources.UnloadUnusedAssets();
    }

    private static void PruneCache()
    {
        if (_cache.Count <= MaxCacheSize)
            return;

        var ordered = _cache.OrderBy(p => p.Value.LastUsed).ToList();
        int removeCount = _cache.Count - MaxCacheSize;

        for (int i = 0; i < removeCount; i++)
        {
            var key = ordered[i].Key;
            var tex = ordered[i].Value.Texture;
            _cache.Remove(key);
            if (tex)
                Resources.UnloadAsset(tex);
        }

        Resources.UnloadUnusedAssets();
    }
}
