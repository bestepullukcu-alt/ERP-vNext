using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.Knowledge.Path;
using Diten.CrmService.Domain.Entities;

namespace Diten.CrmService.Application.Features.Knowledge.Content;

/// <summary>
/// MOD-0162-FU06 (FU06-K7) — the ONE rule for which contents a caller reads in the catalog list and the single read. The
/// tier comes from the caller's permissions only; no request value can choose or widen it. The file endpoints do not use
/// it: they serve consumable content only, whoever asks.
/// </summary>
public enum KnowledgeContentVisibilityTier
{
    /// <summary>A reader (the field rep): published, not archived and effective now.</summary>
    ConsumableNow = 0,

    /// <summary>A path reviewer, author or publisher: also published content whose window has not started yet (a launch is
    /// reviewed before it is effective). Never a draft, never an expired one.</summary>
    PublishedNotExpired = 1,

    /// <summary>A content author: every state.</summary>
    All = 2
}

public static class KnowledgeContentVisibility
{
    public static KnowledgeContentVisibilityTier For(ICallerScope caller)
        => caller.HasPermission(KnowledgePermissions.Manage) ? KnowledgeContentVisibilityTier.All
            : caller.HasPermission(KnowledgePathPermissions.Read)
              || caller.HasPermission(KnowledgePathPermissions.Manage)
              || caller.HasPermission(KnowledgePathPermissions.Publish) ? KnowledgeContentVisibilityTier.PublishedNotExpired
            : KnowledgeContentVisibilityTier.ConsumableNow;

    public static bool Shows(this KnowledgeContentVisibilityTier tier, KnowledgeContent content, DateTimeOffset now)
        => tier switch
        {
            KnowledgeContentVisibilityTier.All => true,
            // Consumable at the later of now and its own start: published, not archived, not expired.
            KnowledgeContentVisibilityTier.PublishedNotExpired =>
                content.IsConsumableAt(content.EffectiveFrom > now ? content.EffectiveFrom : now),
            _ => content.IsConsumableAt(now)
        };
}
