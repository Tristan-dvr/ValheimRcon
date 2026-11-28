namespace ValheimRcon.Commands.Search
{
    public interface ISearchCriteria<in T>
    {
        bool IsMatch(T item);
    }
}
