using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreTask02.models
{
    internal class InstructorModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal bonus { get; set; }
        public string? address { get; set; }
        public decimal Salary { get; set; }
        public int hourRate { get; set; }
        public DepartmentModel Department { get; set; }
        [ForeignKey(nameof(Department.Id))]    
        public int DepartmentId { get; set; }
    }
}
