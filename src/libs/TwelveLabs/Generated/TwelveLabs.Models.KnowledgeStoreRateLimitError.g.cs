
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// A rate-limit error with the same required code and message as other errors, plus queue details when applicable.
    /// </summary>
    public sealed partial class KnowledgeStoreRateLimitError
    {
        /// <summary>
        /// `too_many_requests` means a request rate limit was exceeded. `ingestion_queue_limit_exceeded` means the ingestion queue has reached its capacity.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::TwelveLabs.JsonConverters.KnowledgeStoreRateLimitErrorCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::TwelveLabs.KnowledgeStoreRateLimitErrorCode Code { get; set; }

        /// <summary>
        /// A human-readable string describing the error, intended to be suitable for display in a user interface.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Queue usage details returned with `ingestion_queue_limit_exceeded`. Values are whole item counts for `item_count` or seconds for `video_duration_seconds`. When `additional` exceeds `limit`, retrying unchanged cannot succeed even after the backlog drains; reduce the request or change the limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("params")]
        public global::TwelveLabs.KnowledgeStoreIngestionLimitParams? Params { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeStoreRateLimitError" /> class.
        /// </summary>
        /// <param name="code">
        /// `too_many_requests` means a request rate limit was exceeded. `ingestion_queue_limit_exceeded` means the ingestion queue has reached its capacity.
        /// </param>
        /// <param name="message">
        /// A human-readable string describing the error, intended to be suitable for display in a user interface.
        /// </param>
        /// <param name="params">
        /// Queue usage details returned with `ingestion_queue_limit_exceeded`. Values are whole item counts for `item_count` or seconds for `video_duration_seconds`. When `additional` exceeds `limit`, retrying unchanged cannot succeed even after the backlog drains; reduce the request or change the limit.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KnowledgeStoreRateLimitError(
            global::TwelveLabs.KnowledgeStoreRateLimitErrorCode code,
            string message,
            global::TwelveLabs.KnowledgeStoreIngestionLimitParams? @params)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Params = @params;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeStoreRateLimitError" /> class.
        /// </summary>
        public KnowledgeStoreRateLimitError()
        {
        }

    }
}