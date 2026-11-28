using System;
using UnityEngine;

namespace ValheimRcon.Commands.Search
{
    public struct PrefabComponentCriteria : ISearchCriteria<GameObject>
    {
        private readonly Type[] _componentTypes;

        public PrefabComponentCriteria(params Type[] componentTypes)
        {
            _componentTypes = componentTypes;
        }

        public bool IsMatch(GameObject prefab)
        {
            foreach (var type in _componentTypes)
            {
                if (prefab.GetComponent(type) != null)
                    return true;
            }
            return false;
        }
    }
}
