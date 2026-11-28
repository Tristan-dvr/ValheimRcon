using System.Collections.Generic;

namespace ValheimRcon.Commands.Search
{
    public static class SearchCriteriaExtensions
    {
        public static bool IsMatchAll<T>(this IReadOnlyList<ISearchCriteria<T>> criterias, T item)
        {
            for (int i = 0; i < criterias.Count; i++)
            {
                if (!criterias[i].IsMatch(item))
                    return false;
            }
            return true;
        }
    }
}
