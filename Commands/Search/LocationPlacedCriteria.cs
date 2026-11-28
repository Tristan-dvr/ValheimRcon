namespace ValheimRcon.Commands.Search
{
    public struct LocationPlacedCriteria : ISearchCriteria<ZoneSystem.LocationInstance>
    {
        public bool IsMatch(ZoneSystem.LocationInstance location) => location.m_placed;
    }
}
