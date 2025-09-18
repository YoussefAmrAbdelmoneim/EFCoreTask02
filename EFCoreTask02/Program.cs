using EFCoreTask02.models;

namespace EFCoreTask02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            dbContext dbContext = new dbContext();
            #region Q1
            StudentModel student = new StudentModel()
            {
                FName="Test",
                LName="Test0",
                Age=22,
                Address="jdshd",
                DeptartmentId=1,
            };
            dbContext.Students.Add(student);
            dbContext.SaveChanges();
            dbContext.Students.Select(x => new
            {
                FirstName=x.FName,
                LastName=x.LName,
                Age=x.Age,
                address=x.Address,
                departmentId=x.Id,
            });
            dbContext.SaveChanges();
            dbContext.Students.Remove(student);
            dbContext.SaveChanges();
            #endregion
            #region Q2
            DepartmentModel department = new DepartmentModel()
            {
                Name = "Test",
                HiringDate = new DateTime(2008, 4, 3)
            };
               dbContext.DepartmentModels.Add(department);
            dbContext.SaveChanges();
            #endregion
            #region Q3
            InstructorModel instructor = new InstructorModel()
            {
                Name = "p",
                Salary=999,
                hourRate=7,
                DepartmentId=1
            };
            dbContext.instructors.Add(instructor);
            dbContext.SaveChanges();
            #endregion
            #region Q4
            TopicModel topic = new TopicModel()
            {
                Name="yy"
            };
            dbContext.topics.Add(topic);    
            dbContext.SaveChanges();
            #endregion
            #region Q5
            CourseModel course = new CourseModel()
            {
                Name="p",
                Duration=10,
                Description="RRRR",
                TopicId=1,
            };
            dbContext.courses.Add(course);
            dbContext.SaveChanges();
            #endregion
        }
    }
}
