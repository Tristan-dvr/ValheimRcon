using System.Linq;
using System.Text;

namespace ValheimRcon.Commands.WorldOptions
{
    internal class ShowWorldModifiers : RconCommand
    {
        private readonly StringBuilder _builder = new StringBuilder();

        public override string Command => "worldModifiers";

        public override string Description => "Shows the current world preset and modifiers.";

        public override string Usage => "worldModifiers\n" +
            "Shows the preset, the value of each modifier with its possible values, toggles and available presets.\n" +
            "Change them with:\n" +
            "  setWorldPreset <preset> - apply a preset\n" +
            "  setWorldModifier <modifier> <value> - change one modifier\n" +
            "  addGlobalKey / removeGlobalKey <toggle> - turn a toggle on or off\n" +
            "  resetWorldModifiers - reset everything to default";

        protected override string OnHandle(CommandArgs args)
        {
            _builder.Clear();
            _builder.AppendLine($"Preset: {WorldModifiersUtil.GetCurrentPreset()}");

            _builder.AppendLine("Modifiers:");
            foreach (var slider in WorldModifiersUtil.GetSliders())
            {
                var setting = WorldModifiersUtil.GetCurrentSetting(slider);
                var value = setting != null ? setting.m_modifierValue.ToString() : "Custom";
                _builder.AppendLine($"  {slider.m_modifier}: {value} ({WorldModifiersUtil.FormatOptions(slider)})");
            }

            _builder.AppendLine("Toggles:");
            foreach (var toggle in WorldModifiersUtil.GetToggles().Where(t => !string.IsNullOrEmpty(t.m_enabledKey)))
            {
                var key = toggle.m_enabledKey.ToLower();
                var state = ZoneSystem.instance.GetGlobalKey(key) ? "on" : "off";
                _builder.AppendLine($"  {key}: {state}");
            }

            _builder.Append("Presets: ");
            _builder.Append(string.Join(", ", WorldModifiersUtil.GetAvailablePresets()));
            return _builder.ToString();
        }
    }
}
