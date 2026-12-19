
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// `too_many_requests` means a request rate limit was exceeded. `ingestion_queue_limit_exceeded` means the ingestion queue has reached its capacity.
    /// </summary>
    public enum KnowledgeStoreRateLimitErrorCode
    {
        /// <summary>
        ///
        /// </summary>
        IngestionQueueLimitExceeded,
        /// <summary>
        ///
        /// </summary>
        TooManyRequests,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KnowledgeStoreRateLimitErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KnowledgeStoreRateLimitErrorCode value)
        {
            return value switch
            {
                KnowledgeStoreRateLimitErrorCode.IngestionQueueLimitExceeded => "ingestion_queue_limit_exceeded",
                KnowledgeStoreRateLimitErrorCode.TooManyRequests => "too_many_requests",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KnowledgeStoreRateLimitErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "ingestion_queue_limit_exceeded" => KnowledgeStoreRateLimitErrorCode.IngestionQueueLimitExceeded,
                "too_many_requests" => KnowledgeStoreRateLimitErrorCode.TooManyRequests,
                _ => null,
            };
        }
    }
}