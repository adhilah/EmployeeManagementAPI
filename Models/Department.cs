
namespace WebApplication7.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string DepartmentName { get; set; }

        // Lazy Loading
        public virtual ICollection<Employee> Employees { get; set; }
    }
}