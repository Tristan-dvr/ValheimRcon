using System.Collections.Generic;

namespace ValheimRcon.Commands.Search
{
    public static class ZdoCriteriaArguments
    {
        public const string Usage =
            "  -near <x> <y> <z> <radius> - within a radius around a position\n" +
            "  -zone <x> <y> - in a zone\n" +
            "  -prefab <prefab> - by prefab name\n" +
            "  -creator <creatorId> - built by a player (player ID, not Steam ID)\n" +
            "  -id <id:userid> - by object ID\n" +
            "  -tag <tag> - by tag\n" +
            "  -tag-old <tag> - by tag set before version 1.3.1\n";

        public static bool TryAdd(CommandArgs args, int index, string argument, List<ISearchCriteria<ZDO>> criterias)
        {
            switch (argument)
            {
                case "-near":
                    criterias.Add(new NearCriteria(args.GetVector3(index + 1), args.GetFloat(index + 4)));
                    return true;
                case "-zone":
                    criterias.Add(new ZoneCriteria(args.GetVector2i(index + 1)));
                    return true;
                case "-prefab":
                    criterias.Add(new PrefabCriteria(args.GetString(index + 1)));
                    return true;
                case "-creator":
                    criterias.Add(new CreatorCriteria(args.GetLong(index + 1)));
                    return true;
                case "-id":
                    criterias.Add(new IdCriteria(args.GetObjectId(index + 1)));
                    return true;
                case "-tag":
                    criterias.Add(new TagCriteria(args.GetString(index + 1)));
                    return true;
                case "-tag-old":
                    criterias.Add(new OldTagCriteria(args.GetString(index + 1)));
                    return true;
                default:
                    return false;
            }
        }
    }
}
