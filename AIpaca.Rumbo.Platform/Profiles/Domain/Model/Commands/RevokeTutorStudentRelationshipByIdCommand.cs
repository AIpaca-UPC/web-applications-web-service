using AIpaca.Rumbo.Platform.Profiles.Domain.Model.ValueObjects;

namespace AIpaca.Rumbo.Platform.Profiles.Domain.Model.Commands;

/// <summary>
/// Withdraws one authorization, named by its own identifier.
/// </summary>
/// <remarks>
/// The sibling command names the tutor and the student instead, which answers a different
/// question: "this person must no longer see this child", whichever authorization grants it.
/// This one answers "withdraw exactly this authorization", which is what a screen listing
/// them needs.
/// </remarks>
/// <param name="RelationshipId">Authorization to withdraw.</param>
public record RevokeTutorStudentRelationshipByIdCommand(TutorStudentRelationshipId RelationshipId);