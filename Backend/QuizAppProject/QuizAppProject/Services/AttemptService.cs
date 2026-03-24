using Microsoft.EntityFrameworkCore;
// ✅ DTOs & Interfaces
using QuizAppProject.Interfaces;
using QuizAppProject.Models;
using QuizAppProject.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuizAppProject.Services
{
    public class AttemptService : IAttemptService
    {
        private readonly IRepository<Guid, Quiz> _quizRepo;
        private readonly IRepository<Guid, AttemptAnswer> _attemptRepo;

        public AttemptService(
            IRepository<Guid, Quiz> quizRepo,
            IRepository<Guid, AttemptAnswer> attemptRepo)
        {
            _quizRepo = quizRepo;
            _attemptRepo = attemptRepo;
        }

        public async Task<AttemptResultDto> SubmitAttempt(Guid userId, AttemptSubmitDto request)
        {
            try
            {
                // Load quiz (with Questions & Options) via repository only
                var quiz = await _quizRepo.Query()
                    .Include(q => q.Questions)
                        .ThenInclude(qq => qq.Options)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(q => q.QuizId == request.QuizId)
                    ?? throw new KeyNotFoundException("Quiz not found.");

                // Validate time limit if provided
                if (quiz.TimeLimit.HasValue && request.StartedAtUtc.HasValue && request.EndedAtUtc.HasValue)
                {
                    var elapsed = (request.EndedAtUtc.Value - request.StartedAtUtc.Value).TotalMinutes;
                    if (elapsed - 0.1 > quiz.TimeLimit.Value) // ~6 sec grace
                        throw new InvalidOperationException("Time limit exceeded.");
                }

                var answersMap = request.Answers.ToDictionary(a => a.QuestionId, a => a.ChosenOption);
                var feedback = new List<AttemptFeedbackItemDto>();

                int correct = 0;
                foreach (var question in quiz.Questions)
                {
                    answersMap.TryGetValue(question.QuestionId, out var chosen);

                    // ⚠️ Adjust this if your model stores the correct answer differently
                    var correctOpt = question.Options.CorrectOption;

                    var isCorrect = !string.IsNullOrWhiteSpace(chosen)
                                    && string.Equals(chosen, correctOpt, StringComparison.OrdinalIgnoreCase);

                    if (isCorrect) correct++;

                    feedback.Add(new AttemptFeedbackItemDto
                    {
                        QuestionId = question.QuestionId,
                        CorrectOption = correctOpt,
                        YourOption = chosen,
                        IsCorrect = isCorrect
                    });
                }

                var totalMark = correct;
                var percentage = quiz.Questions.Count > 0
                    ? (double)correct / quiz.Questions.Count * 100.0
                    : 0;

                var attempt = new AttemptAnswer
                {
                    AttemptAnswerId = Guid.NewGuid(),
                    UserId = userId,
                    QuizId = quiz.QuizId,
                    TotalMark = totalMark,
                    Percentage = Math.Round(percentage, 2),
                    CreatedAt = DateTime.UtcNow
                };

                var added = await _attemptRepo.Add(attempt);
                if (added is null)
                    throw new InvalidOperationException("Failed to submit attempt.");

                return new AttemptResultDto
                {
                    AttemptAnswerId = attempt.AttemptAnswerId,
                    QuizId = quiz.QuizId,
                    TotalMark = totalMark,
                    Percentage = attempt.Percentage,
                    Feedback = feedback
                };
            }
            catch (KeyNotFoundException) { throw; }          // preserve 404 semantics
            catch (InvalidOperationException) { throw; }     // business rule or failed add
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("A database error occurred while submitting the attempt.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while submitting the attempt.", ex);
            }
        }

        public async Task<List<AttemptResultDto>> GetAttemptsByUser(Guid userId)
        {
            try
            {
                var attempts = await _attemptRepo.Query()
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.CreatedAt)
                    .AsNoTracking()
                    .ToListAsync();

                return attempts.Select(a => new AttemptResultDto
                {
                    AttemptAnswerId = a.AttemptAnswerId,
                    QuizId = a.QuizId,
                    TotalMark = a.TotalMark,
                    Percentage = a.Percentage,
                    Feedback = new List<AttemptFeedbackItemDto>() // not storing per-question history here
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while fetching attempts for the user.", ex);
            }
        }

        public async Task<AttemptResultDto?> GetAttempt(Guid attemptId)
        {
            try
            {
                var a = await _attemptRepo.Get(attemptId);
                if (a == null) return null;

                return new AttemptResultDto
                {
                    AttemptAnswerId = a.AttemptAnswerId,
                    QuizId = a.QuizId,
                    TotalMark = a.TotalMark,
                    Percentage = a.Percentage,
                    Feedback = new List<AttemptFeedbackItemDto>()
                };
            }
            catch (Exception ex)
            {
                // Preserve nullable contract; add context for upstream handlers/logging
                throw new Exception("Unexpected error while fetching the attempt.", ex);
            }
        }
    }
}