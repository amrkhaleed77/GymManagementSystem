namespace GymManagementSystem.Domain.Entities;

public class Member : Person
{
    public DateTime JoinDate { get; set; }

    public string? Photo { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>();
}
