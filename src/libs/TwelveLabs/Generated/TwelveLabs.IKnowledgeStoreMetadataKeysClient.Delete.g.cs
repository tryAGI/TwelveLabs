#nullable enable

namespace TwelveLabs
{
    public partial interface IKnowledgeStoreMetadataKeysClient
    {
        /// <summary>
        /// Delete a metadata key<br/>
        /// This method removes a metadata key of the `item_metadata` field from every item of the knowledge store that has it. The items stay in the knowledge store, and the `updated_at` field of each changed item changes. The other metadata keys of the item and its `metadata` field do not change.<br/>
        /// The removal is asynchronous. The method returns the metadata key with the `202` status code. To monitor the removal, use the [`GET`](/v1.3/api-reference/knowledge-store-metadata-keys/retrieve) method. When no item has the metadata key, the `GET` method returns a `404` error.<br/>
        /// If you send a request while a removal of the same metadata key runs, the method returns `202`.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="metadataKeyId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.KnowledgeStoreMetadataKey> DeleteAsync(
            string knowledgeStoreId,
            string metadataKeyId,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a metadata key<br/>
        /// This method removes a metadata key of the `item_metadata` field from every item of the knowledge store that has it. The items stay in the knowledge store, and the `updated_at` field of each changed item changes. The other metadata keys of the item and its `metadata` field do not change.<br/>
        /// The removal is asynchronous. The method returns the metadata key with the `202` status code. To monitor the removal, use the [`GET`](/v1.3/api-reference/knowledge-store-metadata-keys/retrieve) method. When no item has the metadata key, the `GET` method returns a `404` error.<br/>
        /// If you send a request while a removal of the same metadata key runs, the method returns `202`.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="metadataKeyId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.AutoSDKHttpResponse<global::TwelveLabs.KnowledgeStoreMetadataKey>> DeleteAsResponseAsync(
            string knowledgeStoreId,
            string metadataKeyId,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}