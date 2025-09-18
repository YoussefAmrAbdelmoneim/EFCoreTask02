using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreTask02.models
{
    internal class StudentModel
    {
        public int Id { get; set; }
        public int Age { get; set; }
        public string? FName { get; set; }
        public string? LName { get; set; }
        public string? Address { get; set; }

        public ICollection<StudentCourse> StudentCourse { get; set; } = new HashSet<StudentCourse>();
        [ForeignKey(nameof(StudentModel.Id))]
        public int DeptartmentId { get; set; }
        [InverseProperty(nameof(Department.Name))]
        public DepartmentModel Department { get; set; }
    }
}
