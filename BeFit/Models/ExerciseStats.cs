namespace BeFit.Models
{
    public class ExerciseStats
    {
        public string NazwaCwiczenia { get; set; } = string.Empty;
        public int IloscPowtorzen {  get; set; } //ile razy wykonane dane cwiczenie
        public int WszystkiePowtorzenia { get; set; } //laczcnie ile powtorzen suma serii * powtorzenia
        public double SredniCiezar {  get; set; }
        public int MaxCiezar { get; set; }
    }
}
