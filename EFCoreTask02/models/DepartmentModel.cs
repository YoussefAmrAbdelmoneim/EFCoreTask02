namespace EFCoreTask02.models
{
    internal class DepartmentModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int InstructorId { get; set; }
        public InstructorModel instructor { get; set; }
        public DateTime HiringDate { get; set; }
        public ICollection<CourseModel> Courses { get; set; }
        public ICollection<StudentModel> students { get; set; }
    }
}
