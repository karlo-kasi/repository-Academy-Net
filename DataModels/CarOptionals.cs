using System.ComponentModel.DataAnnotations;

namespace StartAcademy8.DataModels
{
    public class CarOptionals
    {
        [Key]
        public int Id { get; set; }
        public string CarEnrollment { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
    }
}
