namespace BeFit.Models
{
    public class ExerciseInSession
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string NazwaUzytkownika { get; set; } = string.Empty;

        public int ExerciseTypeId { get; set; }
        public ExerciseType? ExerciseType { get; set; } 

        public int TrainingSessId { get; set; }
        public TrainingSess? TrainingSess { get; set; } 

        public int Obciazenie { get; set; }
        public int Serie {  get; set; }
        public int PowtorzeniaNaSerie { get; set; }

    }
}
