namespace Furni201.Models
{
    public class BLog
    {
        public int Id { get; set; }
       

        public string Title { get; set; }

        public string Text { get; set; }


        public string ImageUrl { get; set; }

        public int EmployeeId { get; set; }

        public Employee? Employee { get; set; }

    }
}
