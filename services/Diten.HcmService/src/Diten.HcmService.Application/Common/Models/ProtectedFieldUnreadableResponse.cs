namespace Diten.HcmService.Application.Common.Models;

/// <summary>All that is said about a record whose encrypted value does not open: what the caller needs to leave it by an exit that is still open.</summary>
public sealed record ProtectedFieldUnreadableResponse(string? RequestStatus, string? ETag);
