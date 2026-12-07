#nullable enable

namespace TwelveLabs
{
    public partial interface IAssetsClient
    {
        /// <summary>
        /// Delete an asset<br/>
        /// This method deletes the specified asset. This action cannot be undone.<br/>
        /// By default, the delete fails with `409 Conflict` if indexed assets reference the asset or knowledge store items use it. Set the `force` query parameter to `true` to delete the asset and these resources in one request. A delete with the `force` query parameter set to `true` deletes:<br/>
        /// - The asset.<br/>
        /// - The indexed assets that reference the asset.<br/>
        /// - The knowledge store items that use the asset, in every knowledge store and with any status.<br/>
        /// Whether or not you set `force`, a successful delete also removes the asset from each entity that uses it. To list these entities first, use the [`GET`](/v1.3/api-reference/entities/list-entities-by-asset) method of the `/assets/{asset_id}/entities` endpoint.<br/>
        /// To see what the request deletes before you set the `force` query parameter to `true`:<br/>
        /// 1. **List the indexed assets that reference the asset**: Call the [`GET`](/v1.3/api-reference/index-content/list-indexed-assets-by-asset) method of the `/assets/{asset_id}/indexed-assets` endpoint.<br/>
        /// 2. **List the knowledge stores with items that use the asset**: Call the [`GET`](/v1.3/api-reference/knowledge-stores/list) method of the `/knowledge-stores` endpoint with the `asset_id` parameter set to the identifier of the asset.<br/>
        /// 3. **List the items that use the asset**: For each knowledge store from step 2, call the [`GET`](/v1.3/api-reference/knowledge-store-items/list) method of the `/knowledge-stores/{knowledge_store_id}/items` endpoint with the `asset_id` parameter set to the identifier of the asset.<br/>
        /// If you do not need the indexed assets and knowledge store items that the request deletes, call this method with the `force` query parameter set to `true`. Otherwise, do not delete the asset.<br/>
        /// **If the delete returns `409 Conflict`**, check the error code:<br/>
        /// - `asset_has_knowledge_store_items`: Knowledge store items use the asset. Complete steps 1 to 3, then decide whether to delete.<br/>
        /// - `asset_has_linked_resources`: Indexed assets reference the asset, and no knowledge store items use it. Complete step 1, then decide whether to delete.<br/>
        /// - `task_cannot_be_deleted`: The `force` query parameter is `true`, and an indexed asset that references the asset has not finished indexing. Retry the request after indexing finishes.
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="force">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAsync(
            string assetId,
            bool? force = default,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete an asset<br/>
        /// This method deletes the specified asset. This action cannot be undone.<br/>
        /// By default, the delete fails with `409 Conflict` if indexed assets reference the asset or knowledge store items use it. Set the `force` query parameter to `true` to delete the asset and these resources in one request. A delete with the `force` query parameter set to `true` deletes:<br/>
        /// - The asset.<br/>
        /// - The indexed assets that reference the asset.<br/>
        /// - The knowledge store items that use the asset, in every knowledge store and with any status.<br/>
        /// Whether or not you set `force`, a successful delete also removes the asset from each entity that uses it. To list these entities first, use the [`GET`](/v1.3/api-reference/entities/list-entities-by-asset) method of the `/assets/{asset_id}/entities` endpoint.<br/>
        /// To see what the request deletes before you set the `force` query parameter to `true`:<br/>
        /// 1. **List the indexed assets that reference the asset**: Call the [`GET`](/v1.3/api-reference/index-content/list-indexed-assets-by-asset) method of the `/assets/{asset_id}/indexed-assets` endpoint.<br/>
        /// 2. **List the knowledge stores with items that use the asset**: Call the [`GET`](/v1.3/api-reference/knowledge-stores/list) method of the `/knowledge-stores` endpoint with the `asset_id` parameter set to the identifier of the asset.<br/>
        /// 3. **List the items that use the asset**: For each knowledge store from step 2, call the [`GET`](/v1.3/api-reference/knowledge-store-items/list) method of the `/knowledge-stores/{knowledge_store_id}/items` endpoint with the `asset_id` parameter set to the identifier of the asset.<br/>
        /// If you do not need the indexed assets and knowledge store items that the request deletes, call this method with the `force` query parameter set to `true`. Otherwise, do not delete the asset.<br/>
        /// **If the delete returns `409 Conflict`**, check the error code:<br/>
        /// - `asset_has_knowledge_store_items`: Knowledge store items use the asset. Complete steps 1 to 3, then decide whether to delete.<br/>
        /// - `asset_has_linked_resources`: Indexed assets reference the asset, and no knowledge store items use it. Complete step 1, then decide whether to delete.<br/>
        /// - `task_cannot_be_deleted`: The `force` query parameter is `true`, and an indexed asset that references the asset has not finished indexing. Retry the request after indexing finishes.
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="force">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::TwelveLabs.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::TwelveLabs.AutoSDKHttpResponse> DeleteAsResponseAsync(
            string assetId,
            bool? force = default,
            global::TwelveLabs.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}