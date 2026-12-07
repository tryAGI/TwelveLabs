
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// The name of the field that contains the metadata key in a knowledge store item. The name has one of the following values:<br/>
    /// - `metadata`: The custom metadata of the source asset. The platform copies it from the `user_metadata` field of the asset.<br/>
    /// - `item_metadata`: The custom metadata of the knowledge store item. You set it when you create or update the item.
    /// </summary>
    public enum KnowledgeStoreMetadataKeyField
    {
        /// <summary>
        /// The custom metadata of the knowledge store item. You set it when you create or update the item.
        /// </summary>
        ItemMetadata,
        /// <summary>
        ///
        /// </summary>
        Metadata,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KnowledgeStoreMetadataKeyFieldExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KnowledgeStoreMetadataKeyField value)
        {
            return value switch
            {
                KnowledgeStoreMetadataKeyField.ItemMetadata => "item_metadata",
                KnowledgeStoreMetadataKeyField.Metadata => "metadata",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KnowledgeStoreMetadataKeyField? ToEnum(string value)
        {
            return value switch
            {
                "item_metadata" => KnowledgeStoreMetadataKeyField.ItemMetadata,
                "metadata" => KnowledgeStoreMetadataKeyField.Metadata,
                _ => null,
            };
        }
    }
}