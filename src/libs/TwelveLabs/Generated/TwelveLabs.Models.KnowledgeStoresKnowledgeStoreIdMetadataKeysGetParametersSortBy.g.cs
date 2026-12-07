
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// Default Value: item_count
    /// </summary>
    public enum KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy
    {
        /// <summary>
        ///
        /// </summary>
        ItemCount,
        /// <summary>
        ///
        /// </summary>
        Key,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy value)
        {
            return value switch
            {
                KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy.ItemCount => "item_count",
                KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy.Key => "key",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy? ToEnum(string value)
        {
            return value switch
            {
                "item_count" => KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy.ItemCount,
                "key" => KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy.Key,
                _ => null,
            };
        }
    }
}