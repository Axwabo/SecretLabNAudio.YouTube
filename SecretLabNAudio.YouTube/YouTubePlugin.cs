using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace SecretLabNAudio.YouTube;

internal sealed class YouTubePlugin : Plugin
{

    public override string Name => "SecretLabNAudio.YouTube";

    public override string Description => "YouTube integration for SecretLabNAudio";

    public override string Author => "Axwabo";

    public override Version RequiredApiVersion { get; } = new(LabApiProperties.CompiledVersion);

    public override void Enable()
    {
    }

    public override void Disable()
    {
    }

}
