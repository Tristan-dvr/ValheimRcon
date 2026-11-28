using System;

namespace ValheimRcon.Commands.Search
{
    public struct NameCriteria<T> : ISearchCriteria<T>
    {
        private readonly string _text;
        private readonly bool _exact;
        private readonly Func<T, string>[] _nameSelectors;

        public NameCriteria(string text, bool exact, params Func<T, string>[] nameSelectors)
        {
            _text = text;
            _exact = exact;
            _nameSelectors = nameSelectors;
        }

        public bool IsMatch(T item)
        {
            foreach (var selector in _nameSelectors)
            {
                if (IsNameMatch(selector(item)))
                    return true;
            }
            return false;
        }

        private bool IsNameMatch(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;

            return _exact
                ? string.Equals(name, _text, StringComparison.OrdinalIgnoreCase)
                : name.IndexOf(_text, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
