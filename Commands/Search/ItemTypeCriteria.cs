using UnityEngine;

namespace ValheimRcon.Commands.Search
{
    public struct ItemTypeCriteria : ISearchCriteria<GameObject>
    {
        private readonly ItemDrop.ItemData.ItemType _itemType;

        public ItemTypeCriteria(ItemDrop.ItemData.ItemType itemType)
        {
            _itemType = itemType;
        }

        public bool IsMatch(GameObject prefab)
        {
            var itemDrop = prefab.GetComponent<ItemDrop>();
            return itemDrop != null && itemDrop.m_itemData.m_shared.m_itemType == _itemType;
        }
    }
}
