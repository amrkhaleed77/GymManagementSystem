namespace GymManagementSystem.Domain.Entities;
public class Trainer : Person
{
    public DateTime HireDate { get; set; }
    public string Speciality { get; set; } = null!;
    public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
}
