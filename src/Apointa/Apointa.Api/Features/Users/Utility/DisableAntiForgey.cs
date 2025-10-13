using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Apointa.Api.Features.Users.Utility;
[AttributeUsage( AttributeTargets.Method |AttributeTargets.Class)]
public class DisableAntiForgey :Attribute , IAntiforgeryMetadata
{
    public bool RequiresValidation { get; }
}