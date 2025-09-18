using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreTask02.models
{
    [PrimaryKey(nameof(StudentCourse.StudentId),nameof(StudentCourse.CourseId))]
    internal class StudentCourse
    {
        public int StudentId { get; set; }
        [InverseProperty(nameof(Student.Id))]
        public StudentModel Student { get; set; }
        public int CourseId { get; set; }
        [InverseProperty(nameof(course.Id))]
        public CourseModel course { get; set; }
        public char Grade { get; set; }
    }
}
