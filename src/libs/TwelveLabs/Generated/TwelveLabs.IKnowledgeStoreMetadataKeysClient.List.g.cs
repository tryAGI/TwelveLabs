#nullable enable

namespace TwelveLabs
{
    public partial interface IKnowledgeStoreMetadataKeysClient
    {
        /// <summary>
        /// List metadata keys<br/>
        /// This method returns a list of the metadata keys in the specified knowledge store. A metadata key appears in the list when at least one item of the knowledge store has it.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageLimit">
        /// Default Value: 10
        /// </param>
        /// <param name="sortBy">
        /// Default Value: item_count
        /// </param>
        /// <param name="sortOption">
        /// Default Value: desc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.KnowledgeStoreMetadataKeysListResponse200> ListAsync(
            string knowledgeStoreId,
            int? page = default,
            int? pageLimit = default,
            global::TwelveLabs.KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy? sortBy = default,
            string? sortOption = default,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List metadata keys<br/>
        /// This method returns a list of the metadata keys in the specified knowledge store. A metadata key appears in the list when at least one item of the knowledge store has it.
        /// </summary>
        /// <param name="knowledgeStoreId"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageLimit">
        /// Default Value: 10
        /// </param>
        /// <param name="sortBy">
        /// Default Value: item_count
        /// </param>
        /// <param name="sortOption">
        /// Default Value: desc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.AutoSDKHttpResponse<global::TwelveLabs.KnowledgeStoreMetadataKeysListResponse200>> ListAsResponseAsync(
            string knowledgeStoreId,
            int? page = default,
            int? pageLimit = default,
            global::TwelveLabs.KnowledgeStoresKnowledgeStoreIdMetadataKeysGetParametersSortBy? sortBy = default,
            string? sortOption = default,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}