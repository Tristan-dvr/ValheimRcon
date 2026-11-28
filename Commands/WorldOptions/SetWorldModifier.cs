using System;
using System.Linq;
using System.Text;

namespace ValheimRcon.Commands.WorldOptions
{
    internal class SetWorldModifier : RconCommand
    {
        private readonly StringBuilder _builder = new StringBuilder();

        public override string Command => "setWorldModifier";

        public override string Description => "Changes one world modifier.";

        public override string Usage
        {
            get
            {
                _builder.Clear();
                _builder.AppendLine("setWorldModifier <modifier> <value>");
                _builder.AppendLine("Modifiers and values:");
                foreach (var slider in WorldModifiersUtil.GetSliders())
                {
                    _builder.AppendLine($"  {slider.m_modifier} - {WorldModifiersUtil.FormatOptions(slider)}");
                }
                _builder.AppendLine("Use worldModifiers to see current values.");
                _builder.AppendLine("Example:");
                _builder.Append("  setWorldModifier combat hard");
                return _builder.ToString();
            }
        }

        protected override string OnHandle(CommandArgs args)
        {
            var modifierName = args.GetString(0);
            if (!Enum.TryParse<WorldModifiers>(modifierName, true, out var modifier)
                || !WorldModifiersUtil.TryGetSlider(modifier, out var slider))
            {
                return $"Unknown modifier {modifierName}. Available modifiers: {GetModifiersText()}";
            }

            var valueName = args.GetString(1);
            KeySlider.SliderSetting setting = null;
            if (Enum.TryParse<WorldModifierOption>(valueName, true, out var value))
            {
                setting = slider.m_settings.FirstOrDefault(s => s.m_modifierValue == value);
            }
            if (setting == null)
            {
                return $"Unknown value {valueName} for {modifier}. Available values: {WorldModifiersUtil.FormatOptions(slider)}";
            }

            WorldModifiersUtil.ApplySetting(slider, setting);
            WorldModifiersUtil.SetPresetKey(WorldModifiersUtil.BuildCustomPresetValue());

            _builder.Clear();
            _builder.AppendLine($"{modifier} set to {setting.m_modifierValue}");
            if (setting.m_keys.Count > 0)
            {
                _builder.AppendLine("Keys:");
                foreach (var key in setting.m_keys)
                {
                    _builder.AppendLine($"  {key.ToLower()}");
                }
            }
            return _builder.ToString();
        }

        private static string GetModifiersText()
        {
            return string.Join(", ", WorldModifiersUtil.GetSliders().Select(s => s.m_modifier));
        }
    }
}
