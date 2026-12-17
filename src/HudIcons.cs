using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace JadeHudEnhancer;

public static class HudIcons
{
    private const int IconSize = 64;
    private static readonly Dictionary<string, Sprite> Cache = new(StringComparer.OrdinalIgnoreCase);

    public static Sprite GetMenuIcon(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;
        return LoadEmbedded($"menu_{key.Trim().ToUpperInvariant()}");
    }

    public static Sprite GetSkillIcon(string skillName)
    {
        if (string.IsNullOrWhiteSpace(skillName)) return null;
        var norm = skillName.Trim().ToLowerInvariant().Replace(" ", "_").Replace("-", "_");
        return LoadEmbedded($"skill_{norm}");
    }

    public static Sprite GetItemIcon(int potionTier, string itemId, out Color tint)
    {
        tint = Color.white;
        if (!string.IsNullOrEmpty(itemId))
        {
            var lower = itemId.ToLowerInvariant();
            if (lower.Contains("candy") || lower.Contains("doce") || lower.Contains("sweet") || lower.Contains("christmas"))
                return LoadEmbedded("potion_3");
            if ((lower.Contains("key") || lower.Contains("chave")) && !lower.Contains("remnant"))
                return LoadEmbedded("item_dungeon_key");

            Sprite gear = null;
            if (lower.Contains("helm") || lower.Contains("elmo") || lower.Contains("helmet"))
                gear = LoadEmbedded("gear_helm");
            else if (lower.Contains("ring") || lower.Contains("anel"))
                gear = LoadEmbedded("gear_ring");
            else if (lower.Contains("neck") || lower.Contains("amulet") || lower.Contains("colar") || lower.Contains("pendant"))
                gear = LoadEmbedded("gear_necklace");

            if (gear != null)
            {
                tint = GetTierColor(lower);
                return gear;
            }
        }
        if (potionTier >= 1 && potionTier <= 3) return LoadEmbedded($"potion_{potionTier}");
        return null;
    }

    private static Color GetTierColor(string lowerId)
    {
        if (lowerId.Contains("cursed") || lowerId.Contains("amaldi"))
            return new Color(0.82f, 0.24f, 0.24f, 1f);
        if (lowerId.Contains("exalted") || lowerId.Contains("exalt"))
            return new Color(0.98f, 0.96f, 0.80f, 1f);
        if (lowerId.Contains("aegis"))
            return new Color(0.80f, 0.58f, 0.18f, 1f);
        if (lowerId.Contains("galvanic") || lowerId.Contains("galvan"))
            return new Color(0.38f, 0.52f, 0.70f, 1f);
        if (lowerId.Contains("steel") || lowerId.Contains("aco"))
            return new Color(0.54f, 0.56f, 0.58f, 1f);
        if (lowerId.Contains("iron") || lowerId.Contains("ferro"))
            return new Color(0.45f, 0.45f, 0.47f, 1f);
        return new Color(0.50f, 0.50f, 0.52f, 1f);
    }

    private static Sprite LoadEmbedded(string iconName)
    {
        if (Cache.TryGetValue(iconName, out var cached)) return cached;

        var asm = Assembly.GetExecutingAssembly();
        string suffix = $".Icons.{iconName}.rgba";
        string resName = null;
        foreach (var n in asm.GetManifestResourceNames())
        {
            if (n.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                resName = n;
                break;
            }
        }
        if (resName == null)
        {
            Cache[iconName] = null;
            return null;
        }

        using var stream = asm.GetManifestResourceStream(resName);
        if (stream == null) return null;
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        byte[] bytes = ms.ToArray();
        if (bytes.Length < IconSize * IconSize * 4) return null;

        var tex = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.hideFlags = HideFlags.HideAndDontSave;

        int idx = 0;
        for (int y = 0; y < IconSize; y++)
        {
            for (int x = 0; x < IconSize; x++)
            {
                float r = bytes[idx++] / 255f;
                float g = bytes[idx++] / 255f;
                float b = bytes[idx++] / 255f;
                float a = bytes[idx++] / 255f;
                tex.SetPixel(x, y, new Color(r, g, b, a));
            }
        }
        tex.Apply();

        var sprite = Sprite.Create(tex, new Rect(0, 0, IconSize, IconSize), new Vector2(0.5f, 0.5f));
        sprite.hideFlags = HideFlags.HideAndDontSave;
        Cache[iconName] = sprite;
        return sprite;
    }
}
