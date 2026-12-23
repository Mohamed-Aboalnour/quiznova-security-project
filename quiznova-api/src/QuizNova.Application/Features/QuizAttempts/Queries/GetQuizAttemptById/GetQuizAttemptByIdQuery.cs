using QuizNova.Application.Common.Caching;
using QuizNova.Application.Common.Interfaces;
using QuizNova.Application.Features.QuizAttempts.DTOs;
using QuizNova.Domain.Common.Results;

namespace QuizNova.Application.Features.QuizAttempts.Queries.GetQuizAttemptById;

public sealed record GetQuizAttemptByIdQuery(
    Guid QuizAttemptId,
    Guid? StudentId = null,
    Guid? InstructorId = null) : ICachedQuery<Result<QuizAttemptDto>>
{

    public string CacheKey => $"quiz_attempts:{QuizAttemptId}:student:{StudentId}:instructor:{InstructorId}";

    public string[] Tags => [CacheTags.QuizAttempts];
}
