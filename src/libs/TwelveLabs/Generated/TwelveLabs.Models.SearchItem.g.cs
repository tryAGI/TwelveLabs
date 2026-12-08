
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// An object that contains the search results.
    /// </summary>
    public sealed partial class SearchItem
    {
        /// <summary>
        /// The start time of the matching video clip, expressed in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        public double? Start { get; set; }

        /// <summary>
        /// The end time of the matching video clip, expressed in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        public double? End { get; set; }

        /// <summary>
        /// A string representing the unique identifier of the video. Once the platform indexes a video, it assigns a unique identifier. Note that this is different from the identifier of the video indexing task.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        public string? VideoId { get; set; }

        /// <summary>
        /// The relevance ranking assigned by the model. Lower numbers indicate higher relevance, starting with 1 for the most relevant result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rank")]
        public int? Rank { get; set; }

        /// <summary>
        /// If thumbnail generation has been enabled for this index, the platform returns a string representing the URL of the thumbnail. Note that the URL expires in one hour.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thumbnail_url")]
        public string? ThumbnailUrl { get; set; }

        /// <summary>
        /// A transcription of the spoken words that are captured in the video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcription")]
        public string? Transcription { get; set; }

        /// <summary>
        /// A string representing the unique identifier of the video. It only appears when the `group_by=video` parameter is used in the request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Metadata that helps you categorize your assets. The object contains user-defined keys and values, where keys are strings. Each value is a string, a number, a boolean, or an array of strings. Integers must be between -9007199254740991 and 9007199254740991. Send values outside this range, and any identifier you want preserved verbatim, as a string.<br/>
        /// **Example**:<br/>
        /// ```JSON<br/>
        /// "user_metadata": {<br/>
        ///   "category": "recentlyAdded",<br/>
        ///   "batchNumber": 5,<br/>
        ///   "rating": 9.3,<br/>
        ///   "needsReview": true,<br/>
        ///   "hashtags": ["summer", "vlog"]<br/>
        /// }<br/>
        /// ```
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_metadata")]
        public global::System.Collections.Generic.Dictionary<string, global::TwelveLabs.UserMetadataValue>? UserMetadata { get; set; }

        /// <summary>
        /// An array that contains detailed information about the clips that match your query. The platform returns this array only when the `group_by` parameter is set to `video` in the request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clips")]
        public global::System.Collections.Generic.IList<global::TwelveLabs.SearchItemClipsItems>? Clips { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchItem" /> class.
        /// </summary>
        /// <param name="start">
        /// The start time of the matching video clip, expressed in seconds.
        /// </param>
        /// <param name="end">
        /// The end time of the matching video clip, expressed in seconds.
        /// </param>
        /// <param name="videoId">
        /// A string representing the unique identifier of the video. Once the platform indexes a video, it assigns a unique identifier. Note that this is different from the identifier of the video indexing task.
        /// </param>
        /// <param name="rank">
        /// The relevance ranking assigned by the model. Lower numbers indicate higher relevance, starting with 1 for the most relevant result.
        /// </param>
        /// <param name="thumbnailUrl">
        /// If thumbnail generation has been enabled for this index, the platform returns a string representing the URL of the thumbnail. Note that the URL expires in one hour.
        /// </param>
        /// <param name="transcription">
        /// A transcription of the spoken words that are captured in the video.
        /// </param>
        /// <param name="id">
        /// A string representing the unique identifier of the video. It only appears when the `group_by=video` parameter is used in the request.
        /// </param>
        /// <param name="userMetadata">
        /// Metadata that helps you categorize your assets. The object contains user-defined keys and values, where keys are strings. Each value is a string, a number, a boolean, or an array of strings. Integers must be between -9007199254740991 and 9007199254740991. Send values outside this range, and any identifier you want preserved verbatim, as a string.<br/>
        /// **Example**:<br/>
        /// ```JSON<br/>
        /// "user_metadata": {<br/>
        ///   "category": "recentlyAdded",<br/>
        ///   "batchNumber": 5,<br/>
        ///   "rating": 9.3,<br/>
        ///   "needsReview": true,<br/>
        ///   "hashtags": ["summer", "vlog"]<br/>
        /// }<br/>
        /// ```
        /// </param>
        /// <param name="clips">
        /// An array that contains detailed information about the clips that match your query. The platform returns this array only when the `group_by` parameter is set to `video` in the request.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchItem(
            double? start,
            double? end,
            string? videoId,
            int? rank,
            string? thumbnailUrl,
            string? transcription,
            string? id,
            global::System.Collections.Generic.Dictionary<string, global::TwelveLabs.UserMetadataValue>? userMetadata,
            global::System.Collections.Generic.IList<global::TwelveLabs.SearchItemClipsItems>? clips)
        {
            this.Start = start;
            this.End = end;
            this.VideoId = videoId;
            this.Rank = rank;
            this.ThumbnailUrl = thumbnailUrl;
            this.Transcription = transcription;
            this.Id = id;
            this.UserMetadata = userMetadata;
            this.Clips = clips;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchItem" /> class.
        /// </summary>
        public SearchItem()
        {
        }

    }
}