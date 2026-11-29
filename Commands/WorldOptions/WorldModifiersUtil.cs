using System;
using System.Collections.Generic;
using System.Linq;

namespace ValheimRcon.Commands.WorldOptions
{
    // Reads preset and modifier definitions from ServerOptionsGUI data only.
    // The GUI objects may be destroyed on a dedicated server, so no Unity API is called on them.
    internal static class WorldModifiersUtil
    {
        public static IEnumerable<KeyButton> GetPresets() => ServerOptionsGUI.m_presets;

        public static IEnumerable<KeySlider> GetSliders() => ServerOptionsGUI.m_modifiers.OfType<KeySlider>();

        public static IEnumerable<KeyToggle> GetToggles() => ServerOptionsGUI.m_modifiers.OfType<KeyToggle>();

        public static bool TryGetPreset(WorldPresets preset, out KeyButton button)
        {
            button = GetPresets().FirstOrDefault(p => p.m_preset == preset);
            return button != null;
        }

        public static bool TryGetSlider(WorldModifiers modifier, out KeySlider slider)
        {
            slider = GetSliders().FirstOrDefault(s => s.m_modifier == modifier);
            return slider != null;
        }

        public static IEnumerable<WorldPresets> GetAvailablePresets()
        {
            return GetPresets()
                .Select(p => p.m_preset)
                .Where(p => p > WorldPresets.Custom)
                .Distinct();
        }

        public static IEnumerable<WorldModifierOption> GetOptions(KeySlider slider)
        {
            return slider.m_settings.Select(s => s.m_modifierValue);
        }

        public static KeySlider.SliderSetting GetCurrentSetting(KeySlider slider)
        {
            var sliderKeyNames = new HashSet<string>(slider.m_settings.SelectMany(s => s.m_keys).Select(GetKeyName), StringComparer.OrdinalIgnoreCase);
            var currentSliderKeys = new HashSet<string>(
                ZoneSystem.instance.GetGlobalKeys().Where(key => sliderKeyNames.Contains(GetKeyName(key))),
                StringComparer.OrdinalIgnoreCase);

            return slider.m_settings.FirstOrDefault(s => currentSliderKeys.SetEquals(s.m_keys));
        }

        public static void ApplySetting(KeySlider slider, KeySlider.SliderSetting setting)
        {
            var newKeyNames = new HashSet<string>(setting.m_keys.Select(GetKeyName), StringComparer.OrdinalIgnoreCase);
            var keyNamesToRemove = slider.m_settings
                .SelectMany(s => s.m_keys)
                .Select(GetKeyName)
                .Where(name => !newKeyNames.Contains(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var name in keyNamesToRemove)
            {
                if (ZoneSystem.instance.GetGlobalKey(name))
                    ZoneSystem.instance.RemoveGlobalKey(name);
            }

            foreach (var key in setting.m_keys)
            {
                ZoneSystem.instance.SetGlobalKey(key.ToLower());
            }
        }

        public static void SetPresetKey(string value)
        {
            ZoneSystem.instance.SetGlobalKey(global::GlobalKeys.Preset.ToString().ToLower() + " " + value);
        }

        public static string BuildCustomPresetValue()
        {
            var parts = GetSliders()
                .Select(s => (Slider: s, Setting: GetCurrentSetting(s)))
                .Where(s => s.Setting != null)
                .Select(s => s.Slider.m_modifier.ToString().ToLower() + "_" + s.Setting.m_modifierValue.ToString().ToLower());
            return string.Join(":", parts);
        }

        public static string GetCurrentPreset()
        {
            return ZoneSystem.instance.GetGlobalKey(global::GlobalKeys.Preset, out string value) && !string.IsNullOrEmpty(value)
                ? value
                : "none";
        }

        public static string FormatOptions(KeySlider slider)
        {
            return string.Join(", ", GetOptions(slider));
        }

        private static string GetKeyName(string key)
        {
            return ZoneSystem.GetKeyValue(key, out _, out _);
        }
    }
}
