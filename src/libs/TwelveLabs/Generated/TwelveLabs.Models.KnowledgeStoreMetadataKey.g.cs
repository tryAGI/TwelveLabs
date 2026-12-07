
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// A metadata key is defined by its name, its field, and the type of its value. The same key name in the other field, or with another value type, is a separate metadata key.
    /// </summary>
    public sealed partial class KnowledgeStoreMetadataKey
    {
        /// <summary>
        /// The unique identifier of the metadata key. The identifier stays the same for the same field, key name, and value type. Format: `mk_` followed by 32 hexadecimal characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The name of the field that contains the metadata key in a knowledge store item. The name has one of the following values:<br/>
        /// - `metadata`: The custom metadata of the source asset. The platform copies it from the `user_metadata` field of the asset.<br/>
        /// - `item_metadata`: The custom metadata of the knowledge store item. You set it when you create or update the item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::TwelveLabs.JsonConverters.KnowledgeStoreMetadataKeyFieldJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::TwelveLabs.KnowledgeStoreMetadataKeyField Field { get; set; }

        /// <summary>
        /// The name of the metadata key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// The JSON type of the values of the metadata key. In a knowledge store item, each value is a string, a number, a boolean, or an array of strings. The item shows any other value as a string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::TwelveLabs.JsonConverters.KnowledgeStoreMetadataKeyValueTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::TwelveLabs.KnowledgeStoreMetadataKeyValueType ValueType { get; set; }

        /// <summary>
        /// The number of items in the knowledge store that have the metadata key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("item_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long ItemCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeStoreMetadataKey" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the metadata key. The identifier stays the same for the same field, key name, and value type. Format: `mk_` followed by 32 hexadecimal characters.
        /// </param>
        /// <param name="field">
        /// The name of the field that contains the metadata key in a knowledge store item. The name has one of the following values:<br/>
        /// - `metadata`: The custom metadata of the source asset. The platform copies it from the `user_metadata` field of the asset.<br/>
        /// - `item_metadata`: The custom metadata of the knowledge store item. You set it when you create or update the item.
        /// </param>
        /// <param name="key">
        /// The name of the metadata key.
        /// </param>
        /// <param name="valueType">
        /// The JSON type of the values of the metadata key. In a knowledge store item, each value is a string, a number, a boolean, or an array of strings. The item shows any other value as a string.
        /// </param>
        /// <param name="itemCount">
        /// The number of items in the knowledge store that have the metadata key.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KnowledgeStoreMetadataKey(
            string id,
            global::TwelveLabs.KnowledgeStoreMetadataKeyField field,
            string key,
            global::TwelveLabs.KnowledgeStoreMetadataKeyValueType valueType,
            long itemCount)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Field = field;
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.ValueType = valueType;
            this.ItemCount = itemCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeStoreMetadataKey" /> class.
        /// </summary>
        public KnowledgeStoreMetadataKey()
        {
        }

    }
}