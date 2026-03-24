namespace QuizAppProject.Models
{
    public class User
    {
            public Guid UserId { get; set; }
            public string Username { get; set; }
            public string Email { get; set; }
            public string PasswordHash { get; set; }
            public string Salt { get; set; }
            public string Role { get; set; }   // Creator / Taker
            public DateTime CreatedAt { get; set; }

            public UserDetails UserDetails { get; set; }
            public ICollection<Quiz> Quizzes { get; set; }
    }

}
