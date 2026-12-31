namespace Diten.HcmService.Domain.Entities;

/// <summary>Where a value of a draft came from. It names neither the value nor a person.</summary>
public enum DraftValueSource
{
    /// <summary>Written by the owner of the draft.</summary>
    User,

    /// <summary>Copied from the record of the person that was chosen as the same one.</summary>
    Record
}
