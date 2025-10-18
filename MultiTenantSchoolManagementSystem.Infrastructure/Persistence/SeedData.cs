using Microsoft.EntityFrameworkCore;
using MultiTenantSchoolManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Infrastructure.Persistence
{
    public static class SeedData
    {
        public static async Task SeedMasterDbAsync(MasterDbContext context)
        {
            try
            {
                if (!await context.Tenants.AnyAsync())
                {
                    await context.Tenants.AddRangeAsync(
                        new TenantInfo
                        {
                            Id = new Guid("a7c1a7e1-8b2a-4b0a-8a1a-3b9a7b1b3a1a"),
                            SchoolName = "Greenwood High (MSSQL)",
                            DbProvider = "MSSQL",
                            ConnectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=SchoolDb_Greenwood;Trusted_Connection=True;Encrypt=false;MultipleActiveResultSets=true;",
                            //ConnectionString = "Server=.;Database=SchoolDb_Greenwood;Trusted_Connection=True;TrustServerCertificate=True;",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            Model = Domain.Enums.TenancyModel.Isolated
                        },
                         new TenantInfo
                         {
                             Id = new Guid("a7c1a7e1-8b2a-4b0a-8a1a-3b9a7b1b3a2b"),
                             SchoolName = "Shared School Database (MSSQL)",
                             DbProvider = "MSSQL",
                             ConnectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=SchoolSharedDb;Trusted_Connection=True;Encrypt=false;MultipleActiveResultSets=true;",
                             //ConnectionString = "Server=.;Database=SchoolDb_Greenwood;Trusted_Connection=True;TrustServerCertificate=True;",
                             IsActive = true,
                             CreatedAt = DateTime.UtcNow,
                             Model = Domain.Enums.TenancyModel.Shared
                         },
                        new TenantInfo
                        {
                            Id = new Guid("b8d2b8e2-9c3b-5c1b-9b2b-4c1b8c2c4b2b"),
                            SchoolName = "Oakridge Academy (PostgreSQL)",
                            DbProvider = "POSTGRESQL",
                            ConnectionString = "Host=localhost;Database=schooldb_oakridge;Username=postgres;Password=your_password",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            Model = Domain.Enums.TenancyModel.Isolated
                        },
                        new TenantInfo
                        {
                            Id = new Guid("c9e3c9f3-ad4c-6d2c-ac3c-5d2c9d3d5c3c"),
                            SchoolName = "Brightside International (MySQL)",
                            DbProvider = "MYSQL",
                            ConnectionString = "Server=localhost;Database=schooldb_brightside;User=root;Password=your_password;",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            Model = Domain.Enums.TenancyModel.Isolated
                        },
                        new TenantInfo
                        {
                            Id = new Guid("daf4da04-be5d-7e3d-bd4d-6e3dae4e6d4d"),
                            SchoolName = "Summit Peak Global (Oracle)",
                            DbProvider = "ORACLE",
                            ConnectionString = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCL)));User Id=system;Password=your_password;",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            Model = Domain.Enums.TenancyModel.Isolated
                        },
                        new TenantInfo
                        {
                            Id = new Guid("eb05eb15-cf6e-8f4e-cf5e-7f4ebe5e7f5e"),
                            SchoolName = "Riverdale Community (SQLite)",
                            DbProvider = "SQLITE",
                            ConnectionString = "Data Source=SchoolDb_Riverdale.db",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            Model = Domain.Enums.TenancyModel.Isolated
                        },
                        new TenantInfo
                        {
                            Id = new Guid("f0a6f0b6-d07f-905f-d06f-805f0f6f806f"),
                            SchoolName = "Innovate Forward (MongoDB)",
                            DbProvider = "MONGODB",
                            ConnectionString = "mongodb://localhost:27017",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            Model = Domain.Enums.TenancyModel.Isolated
                        },
                        new TenantInfo
                        {
                            Id = new Guid("01b701c7-e180-a160-e170-916016709170"),
                            SchoolName = "CloudSpire Academy (Firestore)",
                            DbProvider = "FIRESTORE",
                            ConnectionString = "your-gcp-project-id", // Project ID for Firestore
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            Model = Domain.Enums.TenancyModel.Isolated
                        }
                    );
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {

            }
        }

        //public static async Task SeedSchoolDbAsync(SchoolDbContext context, Guid tenantId)
        //{
        //    try
        //    {
        //        // Check if the database has already been seeded by looking for any users.
        //        if (await context.Users.AnyAsync())
        //        {
        //            return; // DB has been seeded
        //        }

        //        // --- 1. SEED ROLES ---
        //        var adminRole = new Role { Id = Guid.NewGuid(), Name = "Admin" };
        //        var teacherRole = new Role { Id = Guid.NewGuid(), Name = "Teacher" };
        //        var studentRole = new Role { Id = Guid.NewGuid(), Name = "Student" };
        //        await context.Roles.AddRangeAsync(adminRole, teacherRole, studentRole);

        //        // --- 2. SEED USERS ---
        //        // It's important to hash passwords for seeded users just like for real users.
        //        var adminUser = new User
        //        {
        //            Id = Guid.NewGuid(),
        //            Username = "admin",
        //            Email = "admin@school.com",
        //            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
        //            TenantId = tenantId // Assign the correct TenantId from the parameter
        //        };

        //        var teacherUser = new User
        //        {
        //            Id = Guid.NewGuid(),
        //            Username = "john.doe",
        //            Email = "john.doe@school.com",
        //            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
        //            TenantId = tenantId // Assign the correct TenantId from the parameter
        //        };
        //        await context.Users.AddRangeAsync(adminUser, teacherUser);

        //        // --- 3. ASSIGN ROLES TO USERS ---
        //        adminUser.Roles.Add(adminRole);
        //        teacherUser.Roles.Add(teacherRole);

        //        // --- 4. SEED TEACHERS ---
        //        var teacher1 = new Teacher { Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe", EmployeeId = "T001", Qualification = "M.Sc. Physics" };
        //        var teacher2 = new Teacher { Id = Guid.NewGuid(), FirstName = "Jane", LastName = "Smith", EmployeeId = "T002", Qualification = "M.A. English" };
        //        await context.Teachers.AddRangeAsync(teacher1, teacher2);

        //        // --- 5. SEED SUBJECTS ---
        //        var subject1 = new Subject { Id = Guid.NewGuid(), Name = "Physics", Code = "PHY101" };
        //        var subject2 = new Subject { Id = Guid.NewGuid(), Name = "English", Code = "ENG101" };
        //        var subject3 = new Subject { Id = Guid.NewGuid(), Name = "Mathematics", Code = "MTH101" };
        //        await context.Subjects.AddRangeAsync(subject1, subject2, subject3);

        //        // --- 6. SEED CLASSES ---
        //        var class1 = new SchoolClass { Id = Guid.NewGuid(), Name = "Grade 10 - A", Year = DateTime.UtcNow.Year };
        //        var class2 = new SchoolClass { Id = Guid.NewGuid(), Name = "Grade 11 - B", Year = DateTime.UtcNow.Year };
        //        await context.SchoolClasses.AddRangeAsync(class1, class2);

        //        // --- 7. SEED EXAMS & FEES ---
        //        var midTermExam = new Exam { Id = Guid.NewGuid(), Title = "Mid-Term Exam", StartDate = DateTime.UtcNow.AddMonths(2), EndDate = DateTime.UtcNow.AddMonths(2).AddDays(7) };
        //        var finalExam = new Exam { Id = Guid.NewGuid(), Title = "Final Exam", StartDate = DateTime.UtcNow.AddMonths(5), EndDate = DateTime.UtcNow.AddMonths(5).AddDays(10) };
        //        await context.Exams.AddRangeAsync(midTermExam, finalExam);

        //        var tuitionFee = new Fee { Id = Guid.NewGuid(), FeeType = "Tuition Fee", Amount = 1200.00m, DueDate = DateTime.UtcNow.AddMonths(1) };
        //        var libraryFee = new Fee { Id = Guid.NewGuid(), FeeType = "Library Fee", Amount = 50.00m, DueDate = DateTime.UtcNow.AddMonths(1) };
        //        await context.Fees.AddRangeAsync(tuitionFee, libraryFee);


        //        // Save changes here to ensure all the above entities get their IDs from the database
        //        // before we start creating relationships between them.
        //        await context.SaveChangesAsync();


        //        // --- 8. ESTABLISH RELATIONSHIPS ---

        //        // Assign Subjects to Teachers
        //        teacher1.Subjects.Add(subject1);
        //        teacher1.Subjects.Add(subject3); // John Doe teaches Physics and Math
        //        teacher2.Subjects.Add(subject2); // Jane Smith teaches English

        //        // Seed Students and assign them to classes
        //        var student1 = new Student { Id = Guid.NewGuid(), FirstName = "Alice", LastName = "Williams", AdmissionNumber = "S001", DateOfBirth = new DateTime(2009, 5, 10), SchoolClassId = class1.Id };
        //        var student2 = new Student { Id = Guid.NewGuid(), FirstName = "Bob", LastName = "Brown", AdmissionNumber = "S002", DateOfBirth = new DateTime(2008, 8, 15), SchoolClassId = class2.Id };
        //        var student3 = new Student { Id = Guid.NewGuid(), FirstName = "Charlie", LastName = "Davis", AdmissionNumber = "S003", DateOfBirth = new DateTime(2009, 2, 20), SchoolClassId = class1.Id };
        //        await context.Students.AddRangeAsync(student1, student2, student3);

        //        // Save the final changes, which include all the relationships.
        //        await context.SaveChangesAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        // In a real application, you would use a proper logging framework.
        //        Console.WriteLine($"An error occurred while seeding the database: {ex.Message}");
        //    }
        //}


    }
}