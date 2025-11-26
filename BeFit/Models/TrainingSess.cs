using Microsoft.EntityFrameworkCore.Sqlite.Query.Internal;

namespace BeFit.Models
{
    public class TrainingSess
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string NazwaUzytkownika { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public List<ExerciseInSession> Exercise { get; set; } = new();
    }
}
