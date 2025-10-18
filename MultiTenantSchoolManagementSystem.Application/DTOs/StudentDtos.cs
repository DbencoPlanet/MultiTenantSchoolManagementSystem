using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiTenantSchoolManagementSystem.Application.DTOs
{

    public record StudentDto(Guid Id, string FirstName, string LastName, DateTime DateOfBirth, string AdmissionNumber, Guid? SchoolClassId);
    public record CreateOrUpdateStudentDto(string FirstName, string LastName, DateTime DateOfBirth, string AdmissionNumber);
    //public record StudentDto(Guid Id, string FirstName, string LastName, DateTime DateOfBirth, string AdmissionNumber);
    //public record CreateStudentDto(string FirstName, string LastName, DateTime DateOfBirth, string AdmissionNumber);
}