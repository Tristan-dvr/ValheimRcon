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
            "  -near <x> <y> <z> <radius> - within a radius around a position\n" +
            "  -zone <x> <y> - in a zone\n" +
            "  -prefab <prefab> - by prefab name\n" +
            "  -creator <creatorId> - built by a player (player ID, not Steam ID)\n" +
            "  -id <id:userid> - by object ID\n" +
            "  -tag <tag> - by tag\n" +
            "  -tag-old <tag> - by tag set before version 1.3.1\n" +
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
                switch (argument.ToLower())
                {
                    case "-prefab":
                        _criterias.Add(new PrefabCriteria(args.GetString(index + 1)));
                        break;
                    case "-creator":
                        _criterias.Add(new CreatorCriteria(args.GetLong(index + 1)));
                        break;
                    case "-id":
                        _criterias.Add(new IdCriteria(args.GetObjectId(index + 1)));
                        break;
                    case "-tag":
                        _criterias.Add(new TagCriteria(args.GetString(index + 1)));
                        break;
                    case "-near":
                        _criterias.Add(new NearCriteria(args.GetVector3(index + 1), args.GetFloat(index + 4)));
                        break;
                    case "-zone":
                        _criterias.Add(new ZoneCriteria(args.GetVector2i(index + 1)));
                        break;
                    case "-tag-old":
                        _criterias.Add(new OldTagCriteria(args.GetString(index + 1)));
                        break;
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
