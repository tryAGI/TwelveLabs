#nullable enable

namespace TwelveLabs
{
    public partial interface IKnowledgeStoreMetadataKeysClient
    {
        /// <summary>
        /// Retrieve a metadata key<br/>
        /// This method retrieves the details of a specific metadata key of a knowledge store.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="metadataKeyId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.KnowledgeStoreMetadataKey> RetrieveAsync(
            string knowledgeStoreId,
            string metadataKeyId,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve a metadata key<br/>
        /// This method retrieves the details of a specific metadata key of a knowledge store.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="metadataKeyId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.AutoSDKHttpResponse<global::TwelveLabs.KnowledgeStoreMetadataKey>> RetrieveAsResponseAsync(
            string knowledgeStoreId,
            string metadataKeyId,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}