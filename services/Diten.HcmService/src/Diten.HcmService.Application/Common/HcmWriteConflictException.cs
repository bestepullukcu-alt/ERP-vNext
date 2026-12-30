namespace Diten.HcmService.Application.Common;

/// <summary>Another request wrote the same record first. The database's own error is not kept: its text can hold values.</summary>
public sealed class HcmWriteConflictException() : Exception("Another request changed the same record.");
