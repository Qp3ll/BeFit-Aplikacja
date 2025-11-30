using Microsoft.EntityFrameworkCore.Sqlite.Query.Internal;
using System.Runtime.InteropServices;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSess
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string NazwaUzytkownika { get; set; } = string.Empty;

        [Display(Name= "Początek sesji")]       
        public DateTime StartTime { get; set; }

        [Display(Name = "Koniec sesji")]
        public DateTime EndTime { get; set; }

        public List<ExerciseInSession> Exercise { get; set; } = new();
    }
}
