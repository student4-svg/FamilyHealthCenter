namespace FamilyHealthCenter.Models
{
    public class Baby
    {
        public int BabyId { get; set; }
        public string FullName { get; set; }
        public double Weight { get; set; }
        public double Hight { get; set; }
        public string MotherName { get; set; }
        public string FatherName { get; set; }
        public DateTime Birthdate { get; set; }
        public string TZ { get; set; }
    }
}
