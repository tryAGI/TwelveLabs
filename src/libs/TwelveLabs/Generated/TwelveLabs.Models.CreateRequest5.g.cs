
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace TwelveLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateRequest5
    {
        /// <summary>
        /// The type of item to create.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asset_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::TwelveLabs.JsonConverters.KnowledgeStoreItemAssetTypeJsonConverter))]
        public global::TwelveLabs.KnowledgeStoreItemAssetType? AssetType { get; set; }

        /// <summary>
        /// The unique identifier of the asset to add to the knowledge store. If you uploaded the asset before your plan moved to the new billing, enable storage accounting for it before you add it to a knowledge store. Use the [Enable storage accounting for an asset](/v1.3/api-reference/manage-assets/enable-storage-accounting) method.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asset_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AssetId { get; set; }

        /// <summary>
        /// Custom metadata for the item, as user-defined key-value pairs. It has the following limits:<br/>
        /// - Up to 50 pairs.<br/>
        /// - Keys are strings of up to 128 characters.<br/>
        /// - String values can have up to 8192 characters.<br/>
        /// - The strings in an array can have up to 8192 characters in total.<br/>
        /// Values can be a string, a number, a boolean, or an array of strings. A nested object, an array containing anything other than strings, and a null value are rejected.<br/>
        /// Integers must be between -9007199254740991 and 9007199254740991. Send a value outside this range, or an identifier that must be preserved verbatim, as a string.<br/>
        /// To change the metadata after you create the item, use the [`PATCH`](/v1.3/api-reference/knowledge-store-items/update-item-metadata) or [`PUT`](/v1.3/api-reference/knowledge-store-items/replace-item-metadata) method of the `/knowledge-stores/{knowledge_store_id}/items/{item_id}/item-metadata` endpoint.<br/>
        /// The knowledge store can have up to 256 metadata keys in total. The count has the following rules:<br/>
        /// - A metadata key is defined by its name, its field, and the type of its value.<br/>
        /// - A key counts once, regardless of the number of items that have it.<br/>
        /// - A key stops counting only when no item in the knowledge store has it.<br/>
        /// - A request adds a new key when no item in the knowledge store has that key.<br/>
        /// - The keys of the `metadata` field of the item, which the platform copies from the asset, count too.<br/>
        /// To list the metadata keys of the knowledge store, use the [`GET`](/v1.3/api-reference/knowledge-store-metadata-keys/list) method of the `/knowledge-stores/{knowledge_store_id}/metadata-keys` endpoint. To remove a metadata key of the `item_metadata` field, use the [`DELETE`](/v1.3/api-reference/knowledge-store-metadata-keys/delete) method of the `/knowledge-stores/{knowledge_store_id}/metadata-keys/{metadata_key_id}` endpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("item_metadata")]
        public global::System.Collections.Generic.Dictionary<string, global::TwelveLabs.KnowledgeStoreMetadataValue>? ItemMetadata { get; set; }

        /// <summary>
        /// Deprecated. Use `item_metadata` instead. The item stores the pairs in its `item_metadata` field and not in its `metadata` field. Send `item_metadata` or `metadata`, not both. A request that sets both returns a `400` error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::System.Collections.Generic.Dictionary<string, global::TwelveLabs.KnowledgeStoreMetadataValue>? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateRequest5" /> class.
        /// </summary>
        /// <param name="assetId">
        /// The unique identifier of the asset to add to the knowledge store. If you uploaded the asset before your plan moved to the new billing, enable storage accounting for it before you add it to a knowledge store. Use the [Enable storage accounting for an asset](/v1.3/api-reference/manage-assets/enable-storage-accounting) method.
        /// </param>
        /// <param name="assetType">
        /// The type of item to create.
        /// </param>
        /// <param name="itemMetadata">
        /// Custom metadata for the item, as user-defined key-value pairs. It has the following limits:<br/>
        /// - Up to 50 pairs.<br/>
        /// - Keys are strings of up to 128 characters.<br/>
        /// - String values can have up to 8192 characters.<br/>
        /// - The strings in an array can have up to 8192 characters in total.<br/>
        /// Values can be a string, a number, a boolean, or an array of strings. A nested object, an array containing anything other than strings, and a null value are rejected.<br/>
        /// Integers must be between -9007199254740991 and 9007199254740991. Send a value outside this range, or an identifier that must be preserved verbatim, as a string.<br/>
        /// To change the metadata after you create the item, use the [`PATCH`](/v1.3/api-reference/knowledge-store-items/update-item-metadata) or [`PUT`](/v1.3/api-reference/knowledge-store-items/replace-item-metadata) method of the `/knowledge-stores/{knowledge_store_id}/items/{item_id}/item-metadata` endpoint.<br/>
        /// The knowledge store can have up to 256 metadata keys in total. The count has the following rules:<br/>
        /// - A metadata key is defined by its name, its field, and the type of its value.<br/>
        /// - A key counts once, regardless of the number of items that have it.<br/>
        /// - A key stops counting only when no item in the knowledge store has it.<br/>
        /// - A request adds a new key when no item in the knowledge store has that key.<br/>
        /// - The keys of the `metadata` field of the item, which the platform copies from the asset, count too.<br/>
        /// To list the metadata keys of the knowledge store, use the [`GET`](/v1.3/api-reference/knowledge-store-metadata-keys/list) method of the `/knowledge-stores/{knowledge_store_id}/metadata-keys` endpoint. To remove a metadata key of the `item_metadata` field, use the [`DELETE`](/v1.3/api-reference/knowledge-store-metadata-keys/delete) method of the `/knowledge-stores/{knowledge_store_id}/metadata-keys/{metadata_key_id}` endpoint.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateRequest5(
            string assetId,
            global::TwelveLabs.KnowledgeStoreItemAssetType? assetType,
            global::System.Collections.Generic.Dictionary<string, global::TwelveLabs.KnowledgeStoreMetadataValue>? itemMetadata)
        {
            this.AssetType = assetType;
            this.AssetId = assetId ?? throw new global::System.ArgumentNullException(nameof(assetId));
            this.ItemMetadata = itemMetadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateRequest5" /> class.
        /// </summary>
        public CreateRequest5()
        {
        }

    }
}