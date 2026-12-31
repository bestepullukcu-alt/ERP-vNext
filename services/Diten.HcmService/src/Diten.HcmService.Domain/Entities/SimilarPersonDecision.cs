namespace Diten.HcmService.Domain.Entities;

/// <summary>What the owner of a draft said about the similar people that were shown.</summary>
public enum SimilarPersonDecision
{
    SamePerson,
    DifferentPerson,

    /// <summary>The same person, who has a pending or an active employment. Nothing is copied and the draft is not linked.</summary>
    SamePersonAlreadyEmployed,

    /// <summary>The same person, who has another open request. Nothing is copied and the draft is not linked.</summary>
    SamePersonOpenRequest
}
