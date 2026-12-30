namespace Diten.HcmService.LocalSeed;

/// <summary>The tool does not do what it was asked for. The reason holds no address and no value.</summary>
public sealed class LocalSeedRefusedException(string reason) : Exception(reason);
