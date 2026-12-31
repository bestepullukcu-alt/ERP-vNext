using System.Text.Json.Nodes;

namespace Diten.HcmService.LocalSeed;

/// <summary>One line of <c>count-legacy.json</c>: what is counted, where, and with which reading steps.</summary>
public sealed record LegacyCountRow(string Name, string Collection, JsonArray Pipeline);
