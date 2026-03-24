namespace QuizAppProject.Models
{
    public class UserDetails
    {
            public Guid UserDetailsId { get; set; }
            public Guid UserId { get; set; }

            public string PhoneNumber { get; set; }
            public string AddressLine1 { get; set; }
            public string AddressLine2 { get; set; }
            public string State { get; set; }
            public string City { get; set; }
            public string Pincode { get; set; }
            public string Name { get; set; }

            public DateTime CreatedAt { get; set; }

            public User User { get; set; }

    }
}
