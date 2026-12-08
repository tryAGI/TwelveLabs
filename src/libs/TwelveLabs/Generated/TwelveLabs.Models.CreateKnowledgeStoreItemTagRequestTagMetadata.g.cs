
#nullable enable

namespace TwelveLabs
{
    /// <summary>
    /// The custom metadata of the tag, as key-value pairs. Send at least one key.<br/>
    /// The metadata has the following limits:<br/>
    /// - Up to 50 pairs.<br/>
    /// - Keys are strings of up to 128 characters.<br/>
    /// - String values can have up to 8192 characters.<br/>
    /// - The strings in an array can have up to 8192 characters in total.<br/>
    /// Values can be a string, a number, a boolean, or an array of strings. A nested object, an array containing anything other than strings, and a null value are rejected.<br/>
    /// Integers must be between -9007199254740991 and 9007199254740991. Send a value outside this range, or an identifier that must be preserved verbatim, as a string.
    /// </summary>
    public sealed partial class CreateKnowledgeStoreItemTagRequestTagMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}