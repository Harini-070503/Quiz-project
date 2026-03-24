using System.ComponentModel.DataAnnotations;

namespace QuizAppProject.Models.DTOs
{

    public class OptionCreateDto
    {
        [Required] public string OptionA { get; set; }
        [Required] public string OptionB { get; set; }
        [Required] public string OptionC { get; set; }
        [Required] public string OptionD { get; set; }

        /// <summary>Only "A" | "B" | "C" | "D"</summary>
        [Required, RegularExpression("A|B|C|D")]
        public string CorrectOption { get; set; }
    }

    public class OptionDto : OptionCreateDto
    {
        public Guid OptionId { get; set; }
    }

    public class QuestionCreateDto
    {
        [Required]
        public string QuestionText { get; set; }

        [Required]
        public OptionCreateDto Options { get; set; }
    }
    public class QuestionDto
    {

        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; }
        public OptionDto Options { get; set; }
    }

}
