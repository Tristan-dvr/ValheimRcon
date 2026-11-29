using System.Collections.Generic;
using System.Linq;
using System.Text;
using ValheimRcon.Commands.Search;
using ValheimRcon.ZDOInfo;

namespace ValheimRcon.Commands
{
    internal class FindObjects : RconCommand
    {
        public override string Command => "findObjects";

        public override string Description => "Finds objects in the world by search criteria.";

        public override string Usage => "findObjects <criteria> [-detailed]\n" +
            "Criteria (at least one, objects must match all of them):\n" +
            ZdoCriteriaArguments.Usage +
            "Options:\n" +
            "  -detailed - show extra object information\n" +
            "Examples:\n" +
            "  findObjects -prefab Boar -near 100 50 200 30\n" +
            "  findObjects -creator 193029 -detailed";

        private readonly List<ISearchCriteria<ZDO>> _criterias = new List<ISearchCriteria<ZDO>>();

        protected override string OnHandle(CommandArgs args)
        {
            _criterias.Clear();
            var detailed = false;
            foreach (var (index, argument) in args.GetOptionalArguments())
            {
                if (ZdoCriteriaArguments.TryAdd(args, index, argument, _criterias))
                    continue;

                switch (argument)
                {
                    case "-detailed":
                        detailed = true;
                        break;
                    default:
                        return $"Unknown argument: {argument}";
                }
            }

            if (!_criterias.Any())
            {
                return "At least one criteria must be provided.";
            }

            var objects = ZDOMan.instance.m_objectsByID.Values
                .Where(zdo => _criterias.IsMatchAll(zdo))
                .ToArray();

            if (objects.Length == 0)
            {
                return "No objects found matching the provided criteria.";
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Found {objects.Length} objects:");
            foreach (var zdo in objects)
            {
                sb.Append('-');
                ZDOInfoUtil.AppendInfo(zdo, sb, detailed);
                sb.AppendLine();
            }
            return sb.ToString().TrimEnd();
        }
    }
}
