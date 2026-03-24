using System.ComponentModel.DataAnnotations;

namespace QuizAppProject.Models.DTOs
{

    public class AttemptSubmitDto
    {
        [Required] public Guid QuizId { get; set; }
        [Required] public Guid UserId { get; set; }

        [Required] public List<AttemptAnswerItemDto> Answers { get; set; }

        // For time-limit validation on server
        public DateTime? StartedAtUtc { get; set; }
        public DateTime? EndedAtUtc { get; set; }
    }

    public class AttemptAnswerItemDto
    {
        [Required] public Guid QuestionId { get; set; }

        /// <summary>Only "A" | "B" | "C" | "D"</summary>
        [Required, RegularExpression("A|B|C|D")]
        public string ChosenOption { get; set; }
    }

    public class AttemptFeedbackItemDto
    {
        public Guid QuestionId { get; set; }
        public string CorrectOption { get; set; }
        public string? YourOption { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class AttemptResultDto
    {

        public Guid AttemptAnswerId { get; set; }
        public Guid QuizId { get; set; }
        public int TotalMark { get; set; }
        public double Percentage { get; set; }
        public List<AttemptFeedbackItemDto> Feedback { get; set; }
    }
}



//public class AttemptDto
//    {
//    }
