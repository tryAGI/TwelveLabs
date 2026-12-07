
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// The JSON type of the values of the metadata key. In a knowledge store item, each value is a string, a number, a boolean, or an array of strings. The item shows any other value as a string.
    /// </summary>
    public enum KnowledgeStoreMetadataKeyValueType
    {
        /// <summary>
        ///
        /// </summary>
        Array,
        /// <summary>
        ///
        /// </summary>
        Boolean,
        /// <summary>
        ///
        /// </summary>
        Null,
        /// <summary>
        ///
        /// </summary>
        Number,
        /// <summary>
        ///
        /// </summary>
        Object,
        /// <summary>
        ///
        /// </summary>
        String,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KnowledgeStoreMetadataKeyValueTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KnowledgeStoreMetadataKeyValueType value)
        {
            return value switch
            {
                KnowledgeStoreMetadataKeyValueType.Array => "array",
                KnowledgeStoreMetadataKeyValueType.Boolean => "boolean",
                KnowledgeStoreMetadataKeyValueType.Null => "null",
                KnowledgeStoreMetadataKeyValueType.Number => "number",
                KnowledgeStoreMetadataKeyValueType.Object => "object",
                KnowledgeStoreMetadataKeyValueType.String => "string",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KnowledgeStoreMetadataKeyValueType? ToEnum(string value)
        {
            return value switch
            {
                "array" => KnowledgeStoreMetadataKeyValueType.Array,
                "boolean" => KnowledgeStoreMetadataKeyValueType.Boolean,
                "null" => KnowledgeStoreMetadataKeyValueType.Null,
                "number" => KnowledgeStoreMetadataKeyValueType.Number,
                "object" => KnowledgeStoreMetadataKeyValueType.Object,
                "string" => KnowledgeStoreMetadataKeyValueType.String,
                _ => null,
            };
        }
    }
}