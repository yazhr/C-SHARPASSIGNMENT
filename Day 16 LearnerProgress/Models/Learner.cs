namespace Day_16_LearnerProgress.Models;

public class Learner
{
    public int LearnerId { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public DateTime CreatedUtc { get; set; }
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
