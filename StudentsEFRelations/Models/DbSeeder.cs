using Microsoft.EntityFrameworkCore;

namespace StudentsEFRelations.Models
{
    public static class DbSeeder
    {
        public static void Seed(IApplicationBuilder applicationBuilder)
        {
            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetService<AppDbContext>();

                context.Database.EnsureCreated();

               
                if (!context.Majors.Any())
                {
                    context.Majors.AddRange(
                        new Major { Name = "Computer Science", Description = "CS Dept" },
                        new Major { Name = "Mathematics", Description = "Math Dept" },
                        new Major { Name = "Physics", Description = "Physics Dept" },
                        new Major { Name = "History", Description = "History Dept" }
                    );
                    context.SaveChanges();
                }

               
                if (!context.Courses.Any())
                {
                    context.Courses.AddRange(
    new Course
    {
        Title = "Intro to Programming",
        Description = "Programming Basics",
        Credits = 3,
        Type = "Required"
    },

    new Course
    {
        Title = "Data Structures",
        Description = "Data Structures Course",
        Credits = 3,
        Type = "Required"
    },

    new Course
    {
        Title = "AI Fundamentals",
        Description = "Introduction to AI",
        Credits = 3,
        Type = "Elective"
    }
);
                }

               
                if (!context.Students.Any())
                {
                    var cs = context.Majors.FirstOrDefault(m => m.Name == "Computer Science");
                    var math = context.Majors.FirstOrDefault(m => m.Name == "Mathematics");
                   


                    var amany = new Student { Name = "amany", MajorId = cs?.MajorId };
                    var tasneem = new Student { Name = "tasneem", MajorId = math?.MajorId };
                    var aya = new Student { Name = "aya", MajorId = math?.MajorId };

                    context.Students.AddRange(amany, tasneem ,aya);
                    context.SaveChanges();


                    context.StudentDetails.AddRange(
                        new StudentDetails { StudentId = amany.StudentId, PhoneNumber = "0922978132", Address = "Albyda" },
                        new StudentDetails { StudentId = tasneem.StudentId, PhoneNumber = "0928505301", Address = "Albyda" },
                        new StudentDetails { StudentId = aya.StudentId, PhoneNumber = "0928505300", Address = "Albyda" }
                    );
                    context.SaveChanges();
                }
            }
        }
    }
}