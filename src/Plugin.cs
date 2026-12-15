using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JadeHudEnhancer;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class Plugin : BasePlugin
{
    public const string PluginGuid = "com.tiohub.jadehudenhancer";
    public const string PluginName = "JadeHudEnhancer";
    public const string PluginVersion = "1.0";

    public override void Load()
    {
        new Harmony(PluginGuid).PatchAll(typeof(HudEnhancerHooks));
        Log.LogInfo($"{PluginName} v{PluginVersion} loaded!");
    }
}

public static class HudEnhancerHooks
{
    private static bool _initialized;
    private static TMP_Text _focusText;
    private static TMP_Text _skillNameText;
    private static Outline _rmbOutline;
    private static int _lastMaxFocus;
    private static string _lastSkillName = "";
    private static bool _lastInsufficientFocus = true;

    private static readonly Color GoldReady = new(0.98f, 0.80f, 0.25f, 1f);
    private static readonly Color GoldSubtle = new(0.75f, 0.62f, 0.35f, 0.55f);
    private static readonly Color DimColor = new(0.25f, 0.25f, 0.28f, 0.65f);

    [HarmonyPatch(typeof(JadeHudSkillSlots), nameof(JadeHudSkillSlots.Tick))]
    [HarmonyPostfix]
    public static void OnTick(JadeHudSkillSlots __instance, SimpleMove character, bool inputBlocked)
    {
        if (__instance == null || character == null) return;

        if (!_initialized)
        {
            TryInitialize(__instance);
        }

        if (_focusText != null && __instance.panels != null && __instance.panels.focusFill != null)
        {
            int cur = Mathf.RoundToInt(character.focus);
            float fill = __instance.panels.focusFill.fillAmount;
            if (fill > 0.02f && cur > 0)
            {
                int est = Mathf.RoundToInt(cur / fill);
                if (est >= cur) _lastMaxFocus = est;
            }

            _focusText.text = _lastMaxFocus > 0 ? $"{cur} / {_lastMaxFocus}" : $"{cur}";
        }

        if (_skillNameText != null)
        {
            string active = __instance.shownActive ?? "";
            if (active != _lastSkillName)
            {
                _lastSkillName = active;
                _skillNameText.text = active;
            }
        }
        if (_rmbOutline != null)
        {
            bool ready = !_lastInsufficientFocus && __instance.shownCooldown <= 0 && !string.IsNullOrEmpty(__instance.shownActive);
            _rmbOutline.effectColor = ready ? GoldReady : DimColor;
        }
    }

    [HarmonyPatch(typeof(JadeHudSkillSlots), nameof(JadeHudSkillSlots.RefreshFocusTint))]
    [HarmonyPostfix]
    public static void OnRefreshFocusTint(JadeHudSkillSlots __instance, bool insufficientFocus)
    {
        _lastInsufficientFocus = insufficientFocus;
        if (_rmbOutline != null)
        {
            bool onCooldown = __instance != null && __instance.shownCooldown > 0;
            _rmbOutline.effectColor = (!insufficientFocus && !onCooldown) ? GoldReady : DimColor;
        }
        if (_focusText != null)
        {
            _focusText.color = insufficientFocus
                ? new Color(0.95f, 0.94f, 0.90f, 1f)
                : new Color(1f, 0.95f, 0.55f, 1f);
        }
    }

    private static void TryInitialize(JadeHudSkillSlots slots)
    {
        if (slots.panels == null || slots.panels.focusFill == null || slots.rightClick == null) return;
        _initialized = true;

        // 1. Focus bar numeric text
        var focusParent = slots.panels.focusFill.transform.parent;
        var templateTmp = slots.panels.xpText != null ? slots.panels.xpText : slots.activeHotkey;
        if (focusParent != null && templateTmp != null)
        {
            var focusGo = UnityEngine.Object.Instantiate(templateTmp.gameObject, focusParent);
            focusGo.name = "JadeHudEnhancer_FocusText";
            _focusText = focusGo.GetComponent<TMP_Text>();
            if (_focusText != null)
            {
                _focusText.text = "0";
                _focusText.fontSize = 12f;
                _focusText.fontStyle = FontStyles.Bold;
                _focusText.alignment = TextAlignmentOptions.Center;
                _focusText.raycastTarget = false;
                AddShadow(focusGo);
                var rt = focusGo.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                }
            }
            AddOutline(focusParent.gameObject, GoldSubtle, 1f);
        }

        // 2. Active skill name above RMB slot
        if (slots.activeHotkey != null)
        {
            var nameGo = UnityEngine.Object.Instantiate(slots.activeHotkey.gameObject, slots.rightClick.transform);
            nameGo.name = "JadeHudEnhancer_SkillName";
            _skillNameText = nameGo.GetComponent<TMP_Text>();
            if (_skillNameText != null)
            {
                _skillNameText.text = "";
                _skillNameText.fontSize = 11f;
                _skillNameText.fontStyle = FontStyles.Bold;
                _skillNameText.color = new Color(0.96f, 0.86f, 0.55f, 1f);
                _skillNameText.alignment = TextAlignmentOptions.Center;
                _skillNameText.enableWordWrapping = false;
                _skillNameText.raycastTarget = false;
                AddShadow(nameGo);
                var rt = nameGo.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0.5f, 1f);
                    rt.anchorMax = new Vector2(0.5f, 1f);
                    rt.pivot = new Vector2(0.5f, 0f);
                    rt.anchoredPosition = new Vector2(0f, 4f);
                    rt.sizeDelta = new Vector2(120f, 18f);
                }
            }
        }

        // 3. Cooldown readability
        if (slots.activeCooldown != null)
        {
            slots.activeCooldown.fontSize = Math.Max(slots.activeCooldown.fontSize, 20f);
            slots.activeCooldown.color = new Color(1f, 0.85f, 0.35f, 1f);
        }

        // 4. Gold outlines on LMB & RMB slots
        if (slots.leftClick != null) AddOutline(slots.leftClick.gameObject, GoldSubtle, 1.2f);
        _rmbOutline = AddOutline(slots.rightClick.gameObject, DimColor, 1.8f);

        // 5. Enhance bottom menu shortcut buttons (B, K, C, M, O) and potion slot (Q)
        EnhanceMenuButtons(slots.rightClick.transform.root);
    }

    private static void EnhanceMenuButtons(Transform root)
    {
        if (root == null) return;
        var buttons = root.GetComponentsInChildren<Button>(true);
        foreach (var btn in buttons)
        {
            if (btn == null) continue;
            var txt = btn.GetComponentInChildren<TMP_Text>(true);
            if (txt == null) continue;
            string t = (txt.text ?? "").Trim();
            if (t == "Q")
            {
                AddOutline(btn.gameObject, GoldSubtle, 1.1f);
                continue;
            }
            var sprite = HudIcons.GetIcon(t);
            if (sprite == null) continue;

            // Move shortcut letter to bottom-right corner (like potion 'Q')
            txt.fontSize = 10f;
            txt.fontStyle = FontStyles.Bold;
            txt.color = new Color(0.95f, 0.88f, 0.65f, 0.95f);
            txt.alignment = TextAlignmentOptions.BottomRight;
            var txtRt = txt.GetComponent<RectTransform>();
            if (txtRt != null)
            {
                txtRt.anchorMin = Vector2.zero;
                txtRt.anchorMax = Vector2.one;
                txtRt.offsetMin = new Vector2(2f, 2f);
                txtRt.offsetMax = new Vector2(-4f, -2f);
            }

            // Add crisp icon centered in the button
            var iconGo = new GameObject($"JadeHudEnhancer_Icon_{t}");
            iconGo.transform.SetParent(btn.transform, false);
            var img = iconGo.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            var iconRt = iconGo.GetComponent<RectTransform>();
            if (iconRt != null)
            {
                iconRt.anchorMin = new Vector2(0.5f, 0.5f);
                iconRt.anchorMax = new Vector2(0.5f, 0.5f);
                iconRt.pivot = new Vector2(0.5f, 0.5f);
                iconRt.anchoredPosition = new Vector2(-2f, 2f);
                iconRt.sizeDelta = new Vector2(20f, 20f);
            }

            AddOutline(btn.gameObject, GoldSubtle, 1.1f);
        }
    }

    private static void AddShadow(GameObject go)
    {
        var shadow = go.GetComponent<Shadow>();
        if (shadow == null) shadow = go.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.90f);
        shadow.effectDistance = new Vector2(1.2f, -1.2f);
    }

    private static Outline AddOutline(GameObject go, Color color, float dist)
    {
        var outline = go.GetComponent<Outline>();
        if (outline == null) outline = go.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(dist, -dist);
        return outline;
    }
}
