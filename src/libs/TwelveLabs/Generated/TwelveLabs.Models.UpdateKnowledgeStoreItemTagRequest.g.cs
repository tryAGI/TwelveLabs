
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateKnowledgeStoreItemTagRequest
    {
        /// <summary>
        /// The new start of the tag, in seconds from the start of the video. It must be less than the duration of the video. The tag must still end after it starts. If you send `null`, the platform returns a `400` error with the `parameter_invalid` code. Omit the field to keep the current start.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_sec")]
        public double? StartSec { get; set; }

        /// <summary>
        /// The new end of the range, in seconds from the start of the video. It must be greater than `start_sec`. It must not exceed the duration of the video. Send `null` to clear the end, which turns a range into a single moment. Omit the field to keep the current end.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_sec")]
        public double? EndSec { get; set; }

        /// <summary>
        /// The keys to change. Send at least one key.<br/>
        /// The metadata has the following limits:<br/>
        /// - Keys are strings of up to 128 characters.<br/>
        /// - String values can have up to 8192 characters.<br/>
        /// - The strings in an array can have up to 8192 characters in total.<br/>
        /// - The tag can have up to 50 pairs after the merge.<br/>
        /// Values can be a string, a number, a boolean, an array of strings, or `null` to delete the key. A key you omit keeps its current value. A nested object and an array containing anything other than strings are rejected.<br/>
        /// Integers must be between -9007199254740991 and 9007199254740991. Send a value outside this range, or an identifier that must be preserved verbatim, as a string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_metadata")]
        public object? TagMetadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateKnowledgeStoreItemTagRequest" /> class.
        /// </summary>
        /// <param name="startSec">
        /// The new start of the tag, in seconds from the start of the video. It must be less than the duration of the video. The tag must still end after it starts. If you send `null`, the platform returns a `400` error with the `parameter_invalid` code. Omit the field to keep the current start.
        /// </param>
        /// <param name="endSec">
        /// The new end of the range, in seconds from the start of the video. It must be greater than `start_sec`. It must not exceed the duration of the video. Send `null` to clear the end, which turns a range into a single moment. Omit the field to keep the current end.
        /// </param>
        /// <param name="tagMetadata">
        /// The keys to change. Send at least one key.<br/>
        /// The metadata has the following limits:<br/>
        /// - Keys are strings of up to 128 characters.<br/>
        /// - String values can have up to 8192 characters.<br/>
        /// - The strings in an array can have up to 8192 characters in total.<br/>
        /// - The tag can have up to 50 pairs after the merge.<br/>
        /// Values can be a string, a number, a boolean, an array of strings, or `null` to delete the key. A key you omit keeps its current value. A nested object and an array containing anything other than strings are rejected.<br/>
        /// Integers must be between -9007199254740991 and 9007199254740991. Send a value outside this range, or an identifier that must be preserved verbatim, as a string.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateKnowledgeStoreItemTagRequest(
            double? startSec,
            double? endSec,
            object? tagMetadata)
        {
            this.StartSec = startSec;
            this.EndSec = endSec;
            this.TagMetadata = tagMetadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateKnowledgeStoreItemTagRequest" /> class.
        /// </summary>
        public UpdateKnowledgeStoreItemTagRequest()
        {
        }

    }
}