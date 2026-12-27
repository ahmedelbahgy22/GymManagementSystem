using GymManagementSystem.Enums;

namespace GymManagementSystem.Models
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialities { get; set; }

        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
    }
}
