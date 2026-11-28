using System;
using System.Linq;
using System.Text;

namespace ValheimRcon.Commands.WorldOptions
{
    internal class SetWorldPreset : RconCommand
    {
        private readonly StringBuilder _builder = new StringBuilder();

        public override string Command => "setWorldPreset";

        public override string Description => "Applies a world modifier preset.";

        public override string Usage => "setWorldPreset <preset>\n" +
            $"  <preset> - {GetPresetsText()}\n" +
            "All world modifiers and toggles are reset before the preset is applied.\n" +
            "Example:\n" +
            "  setWorldPreset hard";

        protected override string OnHandle(CommandArgs args)
        {
            var presetName = args.GetString(0);
            if (!Enum.TryParse<WorldPresets>(presetName, true, out var preset)
                || preset <= WorldPresets.Custom
                || !WorldModifiersUtil.TryGetPreset(preset, out var button))
            {
                return $"Unknown preset {presetName}. Available presets: {GetPresetsText()}";
            }

            ZoneSystem.instance.ResetWorldKeys();
            foreach (var key in button.m_keys)
            {
                ZoneSystem.instance.SetGlobalKey(key.ToLower());
            }
            WorldModifiersUtil.SetPresetKey(preset.ToString().ToLower());

            _builder.Clear();
            _builder.AppendLine($"World preset set to {preset}");
            _builder.AppendLine("Server option keys:");
            foreach (var key in ZNet.World.m_startingGlobalKeys)
            {
                _builder.AppendLine($"  {key}");
            }
            return _builder.ToString();
        }

        private static string GetPresetsText()
        {
            return string.Join(", ", WorldModifiersUtil.GetAvailablePresets());
        }
    }
}
