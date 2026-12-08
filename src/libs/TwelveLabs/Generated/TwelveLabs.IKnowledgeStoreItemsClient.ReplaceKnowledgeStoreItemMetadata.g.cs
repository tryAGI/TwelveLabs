#nullable enable

namespace TwelveLabs
{
    public partial interface IKnowledgeStoreItemsClient
    {
        /// <summary>
        /// Replace the item metadata<br/>
        /// This method replaces the entire `item_metadata` of the specified knowledge store item and returns the item. Unlike the [`PATCH`](/v1.3/api-reference/knowledge-store-items/update-item-metadata) method, which merges your changes with the existing metadata, this method overwrites the stored value in full:<br/>
        /// - A key with a value creates or replaces that key.<br/>
        /// - A key you omit, or set to an empty string (`""`), an empty array (`[]`), or `null`, is removed.<br/>
        /// To clear all item metadata, send an empty object (`{}`) in the `item_metadata` field. The `metadata` field of the item does not change. If the resulting `item_metadata` field contains more than 50 pairs, the request fails. If the request adds new keys and the knowledge store then has more than 256 metadata keys, the request fails. For how the platform counts keys, see the `item_metadata` field of the request.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="itemId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.KnowledgeStoreItem> ReplaceKnowledgeStoreItemMetadataAsync(
            string knowledgeStoreId,
            string itemId,

            global::TwelveLabs.ReplaceKnowledgeStoreItemMetadataRequest request,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace the item metadata<br/>
        /// This method replaces the entire `item_metadata` of the specified knowledge store item and returns the item. Unlike the [`PATCH`](/v1.3/api-reference/knowledge-store-items/update-item-metadata) method, which merges your changes with the existing metadata, this method overwrites the stored value in full:<br/>
        /// - A key with a value creates or replaces that key.<br/>
        /// - A key you omit, or set to an empty string (`""`), an empty array (`[]`), or `null`, is removed.<br/>
        /// To clear all item metadata, send an empty object (`{}`) in the `item_metadata` field. The `metadata` field of the item does not change. If the resulting `item_metadata` field contains more than 50 pairs, the request fails. If the request adds new keys and the knowledge store then has more than 256 metadata keys, the request fails. For how the platform counts keys, see the `item_metadata` field of the request.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="itemId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.AutoSDKHttpResponse<global::TwelveLabs.KnowledgeStoreItem>> ReplaceKnowledgeStoreItemMetadataAsResponseAsync(
            string knowledgeStoreId,
            string itemId,

            global::TwelveLabs.ReplaceKnowledgeStoreItemMetadataRequest request,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace the item metadata<br/>
        /// This method replaces the entire `item_metadata` of the specified knowledge store item and returns the item. Unlike the [`PATCH`](/v1.3/api-reference/knowledge-store-items/update-item-metadata) method, which merges your changes with the existing metadata, this method overwrites the stored value in full:<br/>
        /// - A key with a value creates or replaces that key.<br/>
        /// - A key you omit, or set to an empty string (`""`), an empty array (`[]`), or `null`, is removed.<br/>
        /// To clear all item metadata, send an empty object (`{}`) in the `item_metadata` field. The `metadata` field of the item does not change. If the resulting `item_metadata` field contains more than 50 pairs, the request fails. If the request adds new keys and the knowledge store then has more than 256 metadata keys, the request fails. For how the platform counts keys, see the `item_metadata` field of the request.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="itemId"></param>
        /// <param name="itemMetadata">
        /// The complete `item_metadata` of the item after the request. It has the following limits:<br/>
        /// - Up to 50 pairs.<br/>
        /// - Keys are strings of up to 128 characters.<br/>
        /// - String values can have up to 8192 characters.<br/>
        /// - The strings in an array can have up to 8192 characters in total.<br/>
        /// Values can be a string, a number, a boolean, or an array of strings. A nested object and an array containing anything other than strings are rejected.<br/>
        /// Integers must be between -9007199254740991 and 9007199254740991. Send a value outside this range, or an identifier that must be preserved verbatim, as a string.<br/>
        /// The knowledge store can have up to 256 metadata keys in total. The count has the following rules:<br/>
        /// - A metadata key is defined by its name, its field, and the type of its value.<br/>
        /// - A key counts once, regardless of the number of items that have it.<br/>
        /// - A key stops counting only when no item in the knowledge store has it.<br/>
        /// - A request adds a new key when no item in the knowledge store has that key.<br/>
        /// - The keys of the `metadata` field of the item, which the platform copies from the asset, count too.<br/>
        /// To list the metadata keys of the knowledge store, use the [`GET`](/v1.3/api-reference/knowledge-store-metadata-keys/list) method of the `/knowledge-stores/{knowledge_store_id}/metadata-keys` endpoint. To remove a metadata key of the `item_metadata` field, use the [`DELETE`](/v1.3/api-reference/knowledge-store-metadata-keys/delete) method of the `/knowledge-stores/{knowledge_store_id}/metadata-keys/{metadata_key_id}` endpoint.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.KnowledgeStoreItem> ReplaceKnowledgeStoreItemMetadataAsync(
            string knowledgeStoreId,
            string itemId,
            object itemMetadata,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}