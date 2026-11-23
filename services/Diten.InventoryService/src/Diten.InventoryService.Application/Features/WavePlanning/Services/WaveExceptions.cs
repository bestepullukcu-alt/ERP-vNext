using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Rules;

namespace Diten.InventoryService.Application.Features.WavePlanning.Services;

/// <summary>MOD-0180 DL-3 — builds exception rows and the timeline data that names them (pack §4.4; the timeline is the local GxP trail).</summary>
public static class WaveExceptions
{
    public static WaveException New(Wave wave, WaveExceptionFinding finding, DateTimeOffset detectedAt) => new()
    {
        Id = Guid.NewGuid(),
        CreatedAt = detectedAt,
        UpdatedAt = detectedAt,
        Version = 1,
        WaveId = wave.Id,
        WaveNumber = wave.Number,
        WarehouseId = wave.WarehouseId,
        Kind = finding.Kind,
        SubjectKey = finding.SubjectKey,
        OutboundId = finding.OutboundId,
        OutboundNumber = finding.OutboundNumber,
        TaskId = finding.TaskId,
        TaskNumber = finding.TaskNumber,
        LineSeq = finding.LineSeq,
        DetectedAt = detectedAt,
        Status = WaveExceptionStatus.Open
    };

    public static Dictionary<string, string?> Data(WaveException exception) => new(StringComparer.Ordinal)
    {
        ["exceptionId"] = exception.Id.ToString("D"),
        ["kind"] = exception.Kind.ToString(),
        ["subjectKey"] = exception.SubjectKey,
        ["outboundId"] = exception.OutboundId?.ToString("D"),
        ["outboundNumber"] = exception.OutboundNumber,
        ["taskId"] = exception.TaskId?.ToString("D"),
        ["taskNumber"] = exception.TaskNumber
    };
}
