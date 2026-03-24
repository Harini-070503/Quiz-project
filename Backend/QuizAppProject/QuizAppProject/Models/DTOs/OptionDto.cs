using System;
using System.ComponentModel.DataAnnotations;

namespace QuizAppProject.DTOs.Options
{
    public class OptionCreateDto
    {
        [Required] public string OptionA { get; set; }
        [Required] public string OptionB { get; set; }
        [Required] public string OptionC { get; set; }
        [Required] public string OptionD { get; set; }

        [Required]
        [RegularExpression("A|B|C|D")]
        public string CorrectOption { get; set; }
    }

    public class OptionDto : OptionCreateDto
    {
        public Guid OptionId { get; set; }
    }
}