using System.Collections.Generic;
using System.Linq;
using System.Text;
using ValheimRcon.Commands.Search;
using ValheimRcon.ZDOInfo;

namespace ValheimRcon.Commands
{
    internal class DeleteObjects : RconCommand
    {
        public override string Command => "deleteObjects";

        public override string Description => "Deletes objects in the world by search criteria.";

        public override string Usage => "deleteObjects <criteria> [-force]\n" +
            "Criteria (at least one, objects must match all of them):\n" +
            "  -near <x> <y> <z> <radius> - within a radius around a position\n" +
            "  -zone <x> <y> - in a zone\n" +
            "  -prefab <prefab> - by prefab name\n" +
            "  -creator <creatorId> - built by a player (player ID, not Steam ID)\n" +
            "  -id <id:userid> - by object ID\n" +
            "  -tag <tag> - by tag\n" +
            "Options:\n" +
            "  -force - skip safety checks\n" +
            "Notes:\n" +
            "  -near and -zone need at least one more criteria.\n" +
            "  Deleting every object of a prefab in the world requires -force.\n" +
            "  Deletion cannot be undone, check the result with findObjects first.\n" +
            "Example:\n" +
            "  deleteObjects -near 100 50 200 20 -prefab Rock";

        private readonly List<ISearchCriteria<ZDO>> _criterias = new List<ISearchCriteria<ZDO>>();

        protected override string OnHandle(CommandArgs args)
        {
            var force = false;
            _criterias.Clear();
            var deletingByPosition = false;
            string deletingPrefab = null;
            foreach (var (index, argument) in args.GetOptionalArguments())
            {
                switch (argument.ToLower())
                {
                    case "-creator":
                        _criterias.Add(new CreatorCriteria(args.GetLong(index + 1)));
                        break;
                    case "-id":
                        _criterias.Add(new IdCriteria(args.GetObjectId(index + 1)));
                        break;
                    case "-prefab":
                        deletingPrefab = args.GetString(index + 1);
                        _criterias.Add(new PrefabCriteria(deletingPrefab));
                        break;
                    case "-near":
                        _criterias.Add(new NearCriteria(args.GetVector3(index + 1), args.GetFloat(index + 4)));
                        deletingByPosition = true;
                        break;
                    case "-zone":
                        _criterias.Add(new ZoneCriteria(args.GetVector2i(index + 1)));
                        deletingByPosition = true;
                        break;
                    case "-tag":
                        _criterias.Add(new TagCriteria(args.GetString(index + 1)));
                        break;
                    case "-force":
                        force = true;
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

            if (deletingByPosition && _criterias.Count == 1)
            {
                return "Must provide at least 1 more criteria if use -near or -zone";
            }

            if (!string.IsNullOrEmpty(deletingPrefab)
                && _criterias.Count == 1
                && ZNetScene.instance.GetPrefab(deletingPrefab) != null
                && !force)
            {
                return $"You're about to delete all existing objects of prefab {deletingPrefab} ({objects.Length}) in the world. Use -force if you really want to delete them.";
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Deleting {objects.Length} objects:");
            var deleted = 0;
            foreach (var zdo in objects)
            {
                sb.Append('-');
                ZDOInfoUtil.AppendInfo(zdo, sb);

                if (!zdo.Persistent)
                {
                    sb.AppendLine(" [NOT ALLOWED TO DELETE]");
                }
                else if (force || ZdoUtils.CanModifyZdo(zdo))
                {
                    ZdoUtils.DeleteZDO(zdo);
                    sb.AppendLine(" [DELETED]");
                    deleted++;
                }
                else
                {
                    sb.AppendLine(" [NOT ALLOWED TO DELETE]");
                }

                sb.AppendLine();
            }
            sb.AppendFormat("Deleted {0}/{1} objects", deleted, objects.Length);
            return sb.ToString().TrimEnd();
        }
    }
}
