
#nullable enable

namespace TwelveLabs
{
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
    public sealed partial class CreateRequestItemMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}