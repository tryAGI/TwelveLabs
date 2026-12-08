#nullable enable

namespace TwelveLabs
{
    public partial interface IKnowledgeStoreItemsClient
    {
        /// <summary>
        /// Update the item metadata<br/>
        /// This method updates the `item_metadata` of the specified knowledge store item and returns the item. The platform merges your changes with the existing metadata:<br/>
        /// - A key with a value creates or replaces that key.<br/>
        /// - A key set to `null` deletes that key.<br/>
        /// - A key set to an empty string (`""`) or an empty array (`[]`) is ignored.<br/>
        /// - A key you omit from the request keeps its current value.<br/>
        /// The `metadata` field of the item does not change. If the merged result contains more than 50 pairs, the request fails. If the request adds new keys and the knowledge store then has more than 256 metadata keys, the request fails. For how the platform counts keys, see the `item_metadata` field of the request.<br/>
        /// To replace all item metadata in a single call, use the [`PUT`](/v1.3/api-reference/knowledge-store-items/replace-item-metadata) method of the `/knowledge-stores/{knowledge_store_id}/items/{item_id}/item-metadata` endpoint instead.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="itemId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.KnowledgeStoreItem> UpdateKnowledgeStoreItemMetadataAsync(
            string knowledgeStoreId,
            string itemId,

            global::TwelveLabs.UpdateKnowledgeStoreItemMetadataRequest request,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update the item metadata<br/>
        /// This method updates the `item_metadata` of the specified knowledge store item and returns the item. The platform merges your changes with the existing metadata:<br/>
        /// - A key with a value creates or replaces that key.<br/>
        /// - A key set to `null` deletes that key.<br/>
        /// - A key set to an empty string (`""`) or an empty array (`[]`) is ignored.<br/>
        /// - A key you omit from the request keeps its current value.<br/>
        /// The `metadata` field of the item does not change. If the merged result contains more than 50 pairs, the request fails. If the request adds new keys and the knowledge store then has more than 256 metadata keys, the request fails. For how the platform counts keys, see the `item_metadata` field of the request.<br/>
        /// To replace all item metadata in a single call, use the [`PUT`](/v1.3/api-reference/knowledge-store-items/replace-item-metadata) method of the `/knowledge-stores/{knowledge_store_id}/items/{item_id}/item-metadata` endpoint instead.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="itemId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.AutoSDKHttpResponse<global::TwelveLabs.KnowledgeStoreItem>> UpdateKnowledgeStoreItemMetadataAsResponseAsync(
            string knowledgeStoreId,
            string itemId,

            global::TwelveLabs.UpdateKnowledgeStoreItemMetadataRequest request,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update the item metadata<br/>
        /// This method updates the `item_metadata` of the specified knowledge store item and returns the item. The platform merges your changes with the existing metadata:<br/>
        /// - A key with a value creates or replaces that key.<br/>
        /// - A key set to `null` deletes that key.<br/>
        /// - A key set to an empty string (`""`) or an empty array (`[]`) is ignored.<br/>
        /// - A key you omit from the request keeps its current value.<br/>
        /// The `metadata` field of the item does not change. If the merged result contains more than 50 pairs, the request fails. If the request adds new keys and the knowledge store then has more than 256 metadata keys, the request fails. For how the platform counts keys, see the `item_metadata` field of the request.<br/>
        /// To replace all item metadata in a single call, use the [`PUT`](/v1.3/api-reference/knowledge-store-items/replace-item-metadata) method of the `/knowledge-stores/{knowledge_store_id}/items/{item_id}/item-metadata` endpoint instead.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="itemId"></param>
        /// <param name="itemMetadata">
        /// The keys to change. Send at least one key.<br/>
        /// The metadata has the following limits:<br/>
        /// - Keys are strings of up to 128 characters.<br/>
        /// - String values can have up to 8192 characters.<br/>
        /// - The strings in an array can have up to 8192 characters in total.<br/>
        /// Values can be a string, a number, a boolean, an array of strings, or `null` to delete the key. A nested object and an array containing anything other than strings are rejected.<br/>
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
        global::System.Threading.Tasks.Task<global::TwelveLabs.KnowledgeStoreItem> UpdateKnowledgeStoreItemMetadataAsync(
            string knowledgeStoreId,
            string itemId,
            object itemMetadata,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}