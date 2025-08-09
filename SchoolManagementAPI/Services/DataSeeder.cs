using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagementAPI.Data;
using SchoolManagementAPI.Models;
using SchoolManagementAPI.Services;

namespace SchoolManagementAPI.Services
{
    public class DataSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IAuthService _authService;

        public DataSeeder(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IAuthService authService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _authService = authService;
        }

        public async Task SeedDataAsync()
        {
            // Create roles
            await CreateRolesAsync();

            // Create admin user
            await CreateAdminUserAsync();

            // Seed teachers
            var teachers = await SeedTeachersAsync();

            // Seed classes
            var classes = await SeedClassesAsync(teachers);

            // Seed students
            await SeedStudentsAsync(classes);

            // Seed timetables
            await SeedTimetablesAsync(classes, teachers);

            // Seed attendance
            await SeedAttendanceAsync(classes);

            await _context.SaveChangesAsync();
        }

        private async Task CreateRolesAsync()
        {
            var roles = new[] { "Admin", "Teacher", "Student" };
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private async Task CreateAdminUserAsync()
        {
            var adminEmail = "admin@school.com";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        private async Task<List<Teacher>> SeedTeachersAsync()
        {
            var teachers = new List<Teacher>
            {
                new Teacher { Name = "John Smith", Email = "john.smith@school.com", Subject = "Mathematics", Phone = "123-456-7890" },
                new Teacher { Name = "Sarah Johnson", Email = "sarah.johnson@school.com", Subject = "English", Phone = "123-456-7891" },
                new Teacher { Name = "Michael Brown", Email = "michael.brown@school.com", Subject = "Science", Phone = "123-456-7892" },
                new Teacher { Name = "Emily Davis", Email = "emily.davis@school.com", Subject = "History", Phone = "123-456-7893" },
                new Teacher { Name = "David Wilson", Email = "david.wilson@school.com", Subject = "Physics", Phone = "123-456-7894" }
            };

            foreach (var teacher in teachers)
            {
                if (!_context.Teachers.Any(t => t.Email == teacher.Email))
                {
                    _context.Teachers.Add(teacher);
                }
            }

            await _context.SaveChangesAsync();
            return teachers;
        }

        private async Task<List<Class>> SeedClassesAsync(List<Teacher> teachers)
        {
            // Get the actual teachers from database to ensure they exist
            var savedTeachers = await _context.Teachers.ToListAsync();
            
            var classes = new List<Class>();
            
            if (savedTeachers.Count >= 5)
            {
                classes.AddRange(new[]
                {
                    new Class { Name = "Class 10A", Section = "A", TeacherId = savedTeachers[0].Id },
                    new Class { Name = "Class 10B", Section = "B", TeacherId = savedTeachers[1].Id },
                    new Class { Name = "Class 11A", Section = "A", TeacherId = savedTeachers[2].Id },
                    new Class { Name = "Class 11B", Section = "B", TeacherId = savedTeachers[3].Id },
                    new Class { Name = "Class 12A", Section = "A", TeacherId = savedTeachers[4].Id }
                });
            }
            else
            {
                // If we don't have enough teachers, create classes without teacher assignment
                classes.AddRange(new[]
                {
                    new Class { Name = "Class 10A", Section = "A", TeacherId = null },
                    new Class { Name = "Class 10B", Section = "B", TeacherId = null },
                    new Class { Name = "Class 11A", Section = "A", TeacherId = null },
                    new Class { Name = "Class 11B", Section = "B", TeacherId = null },
                    new Class { Name = "Class 12A", Section = "A", TeacherId = null }
                });
            }

            foreach (var classItem in classes)
            {
                if (!_context.Classes.Any(c => c.Name == classItem.Name && c.Section == classItem.Section))
                {
                    _context.Classes.Add(classItem);
                }
            }

            await _context.SaveChangesAsync();
            return await _context.Classes.ToListAsync();
        }

        private async Task SeedStudentsAsync(List<Class> classes)
        {
            var students = new List<Student>
            {
                // Class 10A students
                new Student { Name = "Alice Johnson", Email = "alice.johnson@student.com", ClassId = classes[0].Id, RollNumber = "10A001", DateOfBirth = new DateTime(2008, 3, 15) },
                new Student { Name = "Bob Smith", Email = "bob.smith@student.com", ClassId = classes[0].Id, RollNumber = "10A002", DateOfBirth = new DateTime(2008, 7, 22) },
                new Student { Name = "Charlie Brown", Email = "charlie.brown@student.com", ClassId = classes[0].Id, RollNumber = "10A003", DateOfBirth = new DateTime(2008, 11, 8) },

                // Class 10B students
                new Student { Name = "Diana Prince", Email = "diana.prince@student.com", ClassId = classes[1].Id, RollNumber = "10B001", DateOfBirth = new DateTime(2008, 4, 12) },
                new Student { Name = "Edward Norton", Email = "edward.norton@student.com", ClassId = classes[1].Id, RollNumber = "10B002", DateOfBirth = new DateTime(2008, 9, 3) },
                new Student { Name = "Fiona Green", Email = "fiona.green@student.com", ClassId = classes[1].Id, RollNumber = "10B003", DateOfBirth = new DateTime(2008, 12, 19) },

                // Class 11A students
                new Student { Name = "George Washington", Email = "george.washington@student.com", ClassId = classes[2].Id, RollNumber = "11A001", DateOfBirth = new DateTime(2007, 2, 22) },
                new Student { Name = "Helen Keller", Email = "helen.keller@student.com", ClassId = classes[2].Id, RollNumber = "11A002", DateOfBirth = new DateTime(2007, 6, 27) },
                new Student { Name = "Ian Fleming", Email = "ian.fleming@student.com", ClassId = classes[2].Id, RollNumber = "11A003", DateOfBirth = new DateTime(2007, 10, 14) },

                // Class 11B students
                new Student { Name = "Julia Roberts", Email = "julia.roberts@student.com", ClassId = classes[3].Id, RollNumber = "11B001", DateOfBirth = new DateTime(2007, 1, 28) },
                new Student { Name = "Kevin Costner", Email = "kevin.costner@student.com", ClassId = classes[3].Id, RollNumber = "11B002", DateOfBirth = new DateTime(2007, 5, 18) },
                new Student { Name = "Lisa Simpson", Email = "lisa.simpson@student.com", ClassId = classes[3].Id, RollNumber = "11B003", DateOfBirth = new DateTime(2007, 8, 9) },

                // Class 12A students
                new Student { Name = "Mark Twain", Email = "mark.twain@student.com", ClassId = classes[4].Id, RollNumber = "12A001", DateOfBirth = new DateTime(2006, 11, 30) },
                new Student { Name = "Nina Simone", Email = "nina.simone@student.com", ClassId = classes[4].Id, RollNumber = "12A002", DateOfBirth = new DateTime(2006, 4, 21) },
                new Student { Name = "Oliver Twist", Email = "oliver.twist@student.com", ClassId = classes[4].Id, RollNumber = "12A003", DateOfBirth = new DateTime(2006, 7, 7) }
            };

            foreach (var student in students)
            {
                if (!_context.Students.Any(s => s.Email == student.Email))
                {
                    _context.Students.Add(student);
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task SeedTimetablesAsync(List<Class> classes, List<Teacher> teachers)
        {
            // Get the actual teachers from database to ensure they exist
            var savedTeachers = await _context.Teachers.ToListAsync();
            
            if (savedTeachers.Count < 5)
            {
                // If we don't have enough teachers, skip timetables for now
                return;
            }

            var timetables = new List<Timetable>();

            // Get the actual classes from database to ensure they exist
            var savedClasses = await _context.Classes.ToListAsync();
            
            if (savedClasses.Count < 2)
            {
                return; // Not enough classes to create timetables
            }

            // Class 10A Timetable
            timetables.AddRange(new[]
            {
                new Timetable { ClassId = savedClasses[0].Id, Subject = "Mathematics", TeacherId = savedTeachers[0].Id, Day = Models.DayOfWeek.Monday, Time = new TimeSpan(8, 0, 0) },
                new Timetable { ClassId = savedClasses[0].Id, Subject = "English", TeacherId = savedTeachers[1].Id, Day = Models.DayOfWeek.Monday, Time = new TimeSpan(9, 0, 0) },
                new Timetable { ClassId = savedClasses[0].Id, Subject = "Science", TeacherId = savedTeachers[2].Id, Day = Models.DayOfWeek.Tuesday, Time = new TimeSpan(8, 0, 0) },
                new Timetable { ClassId = savedClasses[0].Id, Subject = "History", TeacherId = savedTeachers[3].Id, Day = Models.DayOfWeek.Tuesday, Time = new TimeSpan(9, 0, 0) },
                new Timetable { ClassId = savedClasses[0].Id, Subject = "Physics", TeacherId = savedTeachers[4].Id, Day = Models.DayOfWeek.Wednesday, Time = new TimeSpan(8, 0, 0) }
            });

            // Class 10B Timetable
            timetables.AddRange(new[]
            {
                new Timetable { ClassId = savedClasses[1].Id, Subject = "English", TeacherId = savedTeachers[1].Id, Day = Models.DayOfWeek.Monday, Time = new TimeSpan(8, 0, 0) },
                new Timetable { ClassId = savedClasses[1].Id, Subject = "Mathematics", TeacherId = savedTeachers[0].Id, Day = Models.DayOfWeek.Monday, Time = new TimeSpan(9, 0, 0) },
                new Timetable { ClassId = savedClasses[1].Id, Subject = "History", TeacherId = savedTeachers[3].Id, Day = Models.DayOfWeek.Tuesday, Time = new TimeSpan(8, 0, 0) },
                new Timetable { ClassId = savedClasses[1].Id, Subject = "Science", TeacherId = savedTeachers[2].Id, Day = Models.DayOfWeek.Tuesday, Time = new TimeSpan(9, 0, 0) },
                new Timetable { ClassId = savedClasses[1].Id, Subject = "Physics", TeacherId = savedTeachers[4].Id, Day = Models.DayOfWeek.Wednesday, Time = new TimeSpan(8, 0, 0) }
            });

            foreach (var timetable in timetables)
            {
                if (!_context.Timetables.Any(t => t.ClassId == timetable.ClassId && t.Day == timetable.Day && t.Time == timetable.Time))
                {
                    _context.Timetables.Add(timetable);
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task SeedAttendanceAsync(List<Class> classes)
        {
            var students = await _context.Students.ToListAsync();
            var today = DateTime.Today;
            var random = new Random();

            foreach (var student in students)
            {
                // Create attendance for the last 5 days
                for (int i = 0; i < 5; i++)
                {
                    var date = today.AddDays(-i);
                    var status = random.Next(2) == 0 ? Models.AttendanceStatus.Present : Models.AttendanceStatus.Absent;

                    var attendance = new Attendance
                    {
                        Date = date,
                        ClassId = student.ClassId,
                        StudentId = student.Id,
                        Status = status,
                        Remarks = status == Models.AttendanceStatus.Absent ? "Absent" : null
                    };

                    if (!_context.Attendances.Any(a => a.ClassId == attendance.ClassId && a.StudentId == attendance.StudentId && a.Date == attendance.Date))
                    {
                        _context.Attendances.Add(attendance);
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
