namespace FamilyHealthCenter.Models
{
    public class Appointment
    {
        public DateTime TurnDate { get; set; }
        public int AppointmentID { get; set; }
        public int BabyID { get; set; }
        public int NursID { get; set; }
    }
}
