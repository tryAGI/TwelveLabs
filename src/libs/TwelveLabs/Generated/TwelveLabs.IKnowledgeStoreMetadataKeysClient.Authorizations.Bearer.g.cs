
#nullable enable

namespace TwelveLabs
{
    public partial interface IKnowledgeStoreMetadataKeysClient
    {
        /// <summary>
        /// Authorize using bearer authentication.
        /// </summary>
        /// <param name="apiKey"></param>

        public void AuthorizeUsingBearer(
            string apiKey);
    }
}