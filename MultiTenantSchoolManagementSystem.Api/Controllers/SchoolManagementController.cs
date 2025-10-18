using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantSchoolManagementSystem.Application.Common.Interfaces;
using MultiTenantSchoolManagementSystem.Application.DTOs;
using MultiTenantSchoolManagementSystem.Domain.Entities;

namespace MultiTenantSchoolManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/management")]
    [Authorize]
    public class SchoolManagementController : ControllerBase
    {
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<Teacher> _teacherRepo;
        private readonly IRepository<Subject> _subjectRepo;

        public SchoolManagementController(IRepository<Student> studentRepo, IRepository<Teacher> teacherRepo, IRepository<Subject> subjectRepo)
        {
            _studentRepo = studentRepo;
            _teacherRepo = teacherRepo;
            _subjectRepo = subjectRepo;
        }

        [HttpPost("assign-student-to-class")]
        public async Task<IActionResult> AssignStudentToClass(AssignStudentToClassDto dto)
        {
            var student = await _studentRepo.GetByIdAsync(dto.StudentId);
            if (student == null) return NotFound("Student not found.");

            student.SchoolClassId = dto.ClassId;
            await _studentRepo.UpdateAsync(student);
            return Ok();
        }

        [HttpPost("assign-subject-to-teacher")]
        public async Task<IActionResult> AssignSubjectToTeacher(AssignSubjectToTeacherDto dto)
        {
            var teacher = await _teacherRepo.GetByIdAsync(dto.TeacherId);
            if (teacher == null) return NotFound("Teacher not found.");

            var subject = await _subjectRepo.GetByIdAsync(dto.SubjectId);
            if (subject == null) return NotFound("Subject not found.");

            teacher.Subjects.Add(subject);
            await _teacherRepo.SaveChangesAsync(); // Use SaveChanges to handle many-to-many update
            return Ok();
        }
    }
}