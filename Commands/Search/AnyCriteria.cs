using System.Collections.Generic;
using System.Linq;

namespace ValheimRcon.Commands.Search
{
    public struct AnyCriteria<T> : ISearchCriteria<T>
    {
        private readonly IReadOnlyList<ISearchCriteria<T>> _criterias;

        public AnyCriteria(IReadOnlyList<ISearchCriteria<T>> criterias)
        {
            _criterias = criterias;
        }

        public bool IsMatch(T item) => _criterias.Any(c => c.IsMatch(item));
    }
}
