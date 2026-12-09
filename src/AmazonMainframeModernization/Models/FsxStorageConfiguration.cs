using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record FsxStorageConfiguration
{
    /// <summary>
    /// The file system identifier.
    /// </summary>
    [JsonPropertyName("fileSystemId")]
    public required string FileSystemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The mount point for the file system.
    /// </summary>
    [JsonPropertyName("mountPoint")]
    public required string MountPoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
