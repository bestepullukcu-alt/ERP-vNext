namespace Diten.HcmService.Application.Common.Models;

/// <summary>The part of an answer that does not depend on what it carries.</summary>
public interface IResponse
{
    int StatusCode { get; }

    IReadOnlyList<string>? Errors { get; }
}
