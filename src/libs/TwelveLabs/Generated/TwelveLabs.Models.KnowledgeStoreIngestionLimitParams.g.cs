
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// Queue usage details returned with `ingestion_queue_limit_exceeded`. Values are whole item counts for `item_count` or seconds for `video_duration_seconds`. When `additional` exceeds `limit`, retrying unchanged cannot succeed even after the backlog drains; reduce the request or change the limit.
    /// </summary>
    public sealed partial class KnowledgeStoreIngestionLimitParams
    {
        /// <summary>
        /// The backlog dimension whose limit was reached. `item_count` counts unfinished items; `video_duration_seconds` measures their total video duration in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("axis")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Axis { get; set; }

        /// <summary>
        /// The maximum queue usage for this dimension.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Limit { get; set; }

        /// <summary>
        /// The queue usage before this request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Current { get; set; }

        /// <summary>
        /// The additional queue usage the rejected request would have required.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Additional { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeStoreIngestionLimitParams" /> class.
        /// </summary>
        /// <param name="axis">
        /// The backlog dimension whose limit was reached. `item_count` counts unfinished items; `video_duration_seconds` measures their total video duration in seconds.
        /// </param>
        /// <param name="limit">
        /// The maximum queue usage for this dimension.
        /// </param>
        /// <param name="current">
        /// The queue usage before this request.
        /// </param>
        /// <param name="additional">
        /// The additional queue usage the rejected request would have required.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KnowledgeStoreIngestionLimitParams(
            string axis,
            double limit,
            double current,
            double additional)
        {
            this.Axis = axis ?? throw new global::System.ArgumentNullException(nameof(axis));
            this.Limit = limit;
            this.Current = current;
            this.Additional = additional;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowledgeStoreIngestionLimitParams" /> class.
        /// </summary>
        public KnowledgeStoreIngestionLimitParams()
        {
        }

    }
}