namespace ClinicServise.Models
{
    public class Consultation
    {
        public int ConsultationId { get; set; }

        public int PetId { get; set; }

        public int ClientID { get; set; }

        public DateTime ConsultationDate { get; set; }

        public string Description { get; set; }
    }
}
