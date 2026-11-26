namespace EmployeeManagementSequel.Model.Domain
{
    public class Employee
    {
        public Guid id { get; set; }= Guid.NewGuid();
        public string ?  name { get; set; }
        public string ? department { get; set; }
        public double salary { get; set; }
        public string? status { get; set; } = "Active";
    }
}
