using Immediate.Apis.Shared;
using Immediate.Handlers.Shared;
using Microsoft.AspNetCore.Authorization;

namespace Apointa.Api.Features;

[Handler]
[Authorize]
[MapGet("api/test")]
public static partial class TestEndpoint
{
    private async static ValueTask<string> HandleAsync(object _, CancellationToken token)
    {
        return "meow";
    }
}