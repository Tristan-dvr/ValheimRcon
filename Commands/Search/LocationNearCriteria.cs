using UnityEngine;

namespace ValheimRcon.Commands.Search
{
    public struct LocationNearCriteria : ISearchCriteria<ZoneSystem.LocationInstance>
    {
        private readonly Vector2 _center;
        private readonly float _radius;

        public LocationNearCriteria(Vector2 center, float radius)
        {
            _center = center;
            _radius = radius;
        }

        public float GetDistance(ZoneSystem.LocationInstance location)
        {
            var position = location.m_position;
            return new Vector2(position.x - _center.x, position.z - _center.y).magnitude;
        }

        public bool IsMatch(ZoneSystem.LocationInstance location) => GetDistance(location) <= _radius;
    }
}
