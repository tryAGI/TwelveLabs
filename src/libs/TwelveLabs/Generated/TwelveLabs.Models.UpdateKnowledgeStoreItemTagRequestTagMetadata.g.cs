
#nullable enable

namespace TwelveLabs
{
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
    public sealed partial class UpdateKnowledgeStoreItemTagRequestTagMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}