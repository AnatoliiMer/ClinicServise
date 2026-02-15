namespace ClinicServise.Models
{
    public class Pet
    {
        public int PetId { get; set; }

        public int ClientID { get; set; }

        public string Name { get; set; }

        public DateTime Birthday { get; set; }
    }
}
