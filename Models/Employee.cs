using System.ComponentModel.DataAnnotations;

namespace WebApp_Model.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string fullName { get; set; }
        public int Gender { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public long salary { get; set; }
        public int status { get; set; }

    }
}
