namespace WebApplication7.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Foreign Key
        public int DepartmentId { get; set; }

        // Lazy Loading
        public virtual Department Department { get; set; }
    }
}