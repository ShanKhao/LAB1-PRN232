using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Data;

public class LmsDbContext : DbContext
{
    public LmsDbContext(DbContextOptions<LmsDbContext> options) : base(options) { }

    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Semesters (5)
        modelBuilder.Entity<Semester>().HasData(
            new Semester { SemesterId = 1, SemesterName = "Fall 2022",   StartDate = new DateTime(2022, 9,  1), EndDate = new DateTime(2023, 1,  15) },
            new Semester { SemesterId = 2, SemesterName = "Spring 2023", StartDate = new DateTime(2023, 2,  1), EndDate = new DateTime(2023, 6,  15) },
            new Semester { SemesterId = 3, SemesterName = "Summer 2023", StartDate = new DateTime(2023, 6, 20), EndDate = new DateTime(2023, 8,  31) },
            new Semester { SemesterId = 4, SemesterName = "Fall 2023",   StartDate = new DateTime(2023, 9,  1), EndDate = new DateTime(2024, 1,  15) },
            new Semester { SemesterId = 5, SemesterName = "Spring 2024", StartDate = new DateTime(2024, 2,  1), EndDate = new DateTime(2024, 6,  15) }
        );

        // Seed Subjects (10)
        modelBuilder.Entity<Subject>().HasData(
            new Subject { SubjectId =  1, SubjectCode = "CS101", SubjectName = "Introduction to Programming",  Credit = 3 },
            new Subject { SubjectId =  2, SubjectCode = "CS201", SubjectName = "Data Structures & Algorithms", Credit = 4 },
            new Subject { SubjectId =  3, SubjectCode = "CS301", SubjectName = "Database Management Systems",  Credit = 3 },
            new Subject { SubjectId =  4, SubjectCode = "CS401", SubjectName = "Software Engineering",         Credit = 3 },
            new Subject { SubjectId =  5, SubjectCode = "CS501", SubjectName = "Computer Networks",            Credit = 3 },
            new Subject { SubjectId =  6, SubjectCode = "CS601", SubjectName = "Operating Systems",            Credit = 3 },
            new Subject { SubjectId =  7, SubjectCode = "CS701", SubjectName = "Artificial Intelligence",      Credit = 4 },
            new Subject { SubjectId =  8, SubjectCode = "CS801", SubjectName = "Web Development",              Credit = 3 },
            new Subject { SubjectId =  9, SubjectCode = "CS901", SubjectName = "Mobile App Development",       Credit = 3 },
            new Subject { SubjectId = 10, SubjectCode = "CS010", SubjectName = "Cloud Computing",              Credit = 3 }
        );

        // Seed Courses (20) — 4 per semester
        modelBuilder.Entity<Course>().HasData(
            new Course { CourseId =  1, CourseName = "Intro Programming - Fall 2022",      SemesterId = 1 },
            new Course { CourseId =  2, CourseName = "Data Structures - Fall 2022",         SemesterId = 1 },
            new Course { CourseId =  3, CourseName = "Database Systems - Fall 2022",        SemesterId = 1 },
            new Course { CourseId =  4, CourseName = "Software Engineering - Fall 2022",    SemesterId = 1 },
            new Course { CourseId =  5, CourseName = "Computer Networks - Spring 2023",     SemesterId = 2 },
            new Course { CourseId =  6, CourseName = "Operating Systems - Spring 2023",     SemesterId = 2 },
            new Course { CourseId =  7, CourseName = "AI Fundamentals - Spring 2023",       SemesterId = 2 },
            new Course { CourseId =  8, CourseName = "Web Development - Spring 2023",       SemesterId = 2 },
            new Course { CourseId =  9, CourseName = "Mobile Dev - Summer 2023",            SemesterId = 3 },
            new Course { CourseId = 10, CourseName = "Cloud Computing - Summer 2023",       SemesterId = 3 },
            new Course { CourseId = 11, CourseName = "Intro Programming - Summer 2023",     SemesterId = 3 },
            new Course { CourseId = 12, CourseName = "Database Systems - Summer 2023",      SemesterId = 3 },
            new Course { CourseId = 13, CourseName = "Data Structures - Fall 2023",         SemesterId = 4 },
            new Course { CourseId = 14, CourseName = "Software Engineering - Fall 2023",    SemesterId = 4 },
            new Course { CourseId = 15, CourseName = "AI Fundamentals - Fall 2023",         SemesterId = 4 },
            new Course { CourseId = 16, CourseName = "Computer Networks - Fall 2023",       SemesterId = 4 },
            new Course { CourseId = 17, CourseName = "Web Development - Spring 2024",       SemesterId = 5 },
            new Course { CourseId = 18, CourseName = "Cloud Computing - Spring 2024",       SemesterId = 5 },
            new Course { CourseId = 19, CourseName = "Mobile Dev - Spring 2024",            SemesterId = 5 },
            new Course { CourseId = 20, CourseName = "Operating Systems - Spring 2024",     SemesterId = 5 }
        );

        // Seed Students (50)
        var students = new List<Student>();
        var firstNames = new[] { "Nguyen", "Tran", "Le", "Pham", "Hoang", "Vu", "Dang", "Bui", "Do", "Ngo" };
        var lastNames  = new[] { "An", "Binh", "Chi", "Dat", "Em", "Giang", "Ha", "Hung", "Kha", "Lan",
                                 "Mai", "Nam", "Oanh", "Phu", "Quyen", "Son", "Thu", "Uyen", "Van", "Yen",
                                 "Anh", "Bach", "Cau", "Dieu", "Duc", "Gau", "Hong", "Huy", "Kien", "Linh",
                                 "My", "Nhi", "Oanh2", "Phat", "Quan", "Sang", "Tam", "Tuan", "Vinh", "Xuan",
                                 "Ai", "Bay", "Cat", "Dan", "Dai", "Giao", "Hoa", "Khoi", "Lam", "Minh" };
        for (int i = 1; i <= 50; i++)
        {
            var firstName = firstNames[(i - 1) % firstNames.Length];
            var lastName  = lastNames[i - 1];
            students.Add(new Student
            {
                StudentId   = i,
                FullName    = $"{firstName} {lastName}",
                Email       = $"student{i:D2}@lms.edu.vn",
                DateOfBirth = new DateTime(2000 + (i % 5), (i % 12) + 1, (i % 28) + 1)
            });
        }
        modelBuilder.Entity<Student>().HasData(students);

        // Seed Enrollments (500) — 25 per course, varying status
        var statuses     = new[] { "Active", "Completed", "Dropped" };
        var enrollments  = new List<Enrollment>();
        int enrollId     = 1;
        var enrollDate   = new DateTime(2022, 9, 5);

        for (int courseId = 1; courseId <= 20; courseId++)
        {
            for (int s = 0; s < 25; s++)
            {
                int studentId = ((courseId - 1) * 25 + s) % 50 + 1;
                enrollments.Add(new Enrollment
                {
                    EnrollmentId = enrollId++,
                    StudentId    = studentId,
                    CourseId     = courseId,
                    EnrollDate   = enrollDate.AddDays((courseId - 1) * 7 + s),
                    Status       = statuses[(enrollId) % statuses.Length]
                });
            }
        }
        modelBuilder.Entity<Enrollment>().HasData(enrollments);
    }
}
