using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentManagementApi.DTOs;
using StudentManagementApi.Models;

namespace StudentManagementApi.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync(string? search, string? department, int? semester);
        Task<Student?> GetStudentByIdAsync(int id);
        Task<Student?> GetStudentByEnrollmentAsync(string enrollmentNo);
        Task<Student> CreateStudentAsync(CreateStudentDto dto);
        Task<Student?> UpdateStudentAsync(int id, UpdateStudentDto dto);
        Task<bool> DeleteStudentAsync(int id);
        Task<StudentStatsDto> GetStatisticsAsync();
    }

    public class StudentService : IStudentService
    {
        private static readonly List<Student> _students = new()
        {
            new Student
            {
                Id = 1,
                EnrollmentNo = "92400103142",
                FullName = "Ankit Raj Sharma",
                Email = "ankitrajsharma.125891@marwadiuniversity.ac.in",
                Department = "Computer Engineering",
                Semester = 5,
                CGPA = 9.45m,
                EnrollmentDate = new DateTime(2024, 7, 15),
                IsActive = true
            },
            new Student
            {
                Id = 2,
                EnrollmentNo = "92400103460",
                FullName = "Ayush Sharma",
                Email = "ayush.sharma@marwadiuniversity.ac.in",
                Department = "Computer Engineering",
                Semester = 5,
                CGPA = 9.10m,
                EnrollmentDate = new DateTime(2024, 7, 15),
                IsActive = true
            },
            new Student
            {
                Id = 3,
                EnrollmentNo = "92400103235",
                FullName = "Kanhaiya Kumar Jha",
                Email = "kanhaiya.jha@marwadiuniversity.ac.in",
                Department = "Information Technology",
                Semester = 5,
                CGPA = 8.85m,
                EnrollmentDate = new DateTime(2024, 7, 18),
                IsActive = true
            },
            new Student
            {
                Id = 4,
                EnrollmentNo = "92400103115",
                FullName = "Kritika Kumari",
                Email = "kritika.kumari@marwadiuniversity.ac.in",
                Department = "Computer Engineering",
                Semester = 5,
                CGPA = 9.20m,
                EnrollmentDate = new DateTime(2024, 7, 20),
                IsActive = true
            },
            new Student
            {
                Id = 5,
                EnrollmentNo = "92400103180",
                FullName = "Alok Kumar Giri",
                Email = "alok.giri@marwadiuniversity.ac.in",
                Department = "Mechanical Engineering",
                Semester = 5,
                CGPA = 8.40m,
                EnrollmentDate = new DateTime(2024, 7, 22),
                IsActive = true
            },
            new Student
            {
                Id = 6,
                EnrollmentNo = "92400103099",
                FullName = "Rohan Verma",
                Email = "rohan.verma@marwadiuniversity.ac.in",
                Department = "Information Technology",
                Semester = 3,
                CGPA = 7.90m,
                EnrollmentDate = new DateTime(2025, 7, 10),
                IsActive = true
            },
            new Student
            {
                Id = 7,
                EnrollmentNo = "92400103210",
                FullName = "Priya Nair",
                Email = "priya.nair@marwadiuniversity.ac.in",
                Department = "Civil Engineering",
                Semester = 7,
                CGPA = 8.65m,
                EnrollmentDate = new DateTime(2023, 7, 12),
                IsActive = true
            }
        };

        private static readonly object _lock = new();

        public Task<IEnumerable<Student>> GetAllStudentsAsync(string? search, string? department, int? semester)
        {
            lock (_lock)
            {
                var query = _students.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim();
                    query = query.Where(s => s.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                             s.EnrollmentNo.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                             s.Email.Contains(search, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(department) && department != "All")
                {
                    query = query.Where(s => s.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
                }

                if (semester.HasValue && semester.Value > 0)
                {
                    query = query.Where(s => s.Semester == semester.Value);
                }

                return Task.FromResult<IEnumerable<Student>>(query.OrderBy(s => s.Id).ToList());
            }
        }

        public Task<Student?> GetStudentByIdAsync(int id)
        {
            lock (_lock)
            {
                var student = _students.FirstOrDefault(s => s.Id == id);
                return Task.FromResult(student);
            }
        }

        public Task<Student?> GetStudentByEnrollmentAsync(string enrollmentNo)
        {
            lock (_lock)
            {
                var student = _students.FirstOrDefault(s => s.EnrollmentNo.Equals(enrollmentNo, StringComparison.OrdinalIgnoreCase));
                return Task.FromResult(student);
            }
        }

        public Task<Student> CreateStudentAsync(CreateStudentDto dto)
        {
            lock (_lock)
            {
                // Check for duplicate enrollment number
                if (_students.Any(s => s.EnrollmentNo.Equals(dto.EnrollmentNo, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException($"Student with Enrollment No '{dto.EnrollmentNo}' already exists.");
                }

                int newId = _students.Count > 0 ? _students.Max(s => s.Id) + 1 : 1;
                var student = new Student
                {
                    Id = newId,
                    EnrollmentNo = dto.EnrollmentNo,
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Department = dto.Department,
                    Semester = dto.Semester,
                    CGPA = dto.CGPA,
                    EnrollmentDate = DateTime.Today,
                    IsActive = true
                };

                _students.Add(student);
                return Task.FromResult(student);
            }
        }

        public Task<Student?> UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            lock (_lock)
            {
                var student = _students.FirstOrDefault(s => s.Id == id);
                if (student == null)
                {
                    return Task.FromResult<Student?>(null);
                }

                student.FullName = dto.FullName;
                student.Email = dto.Email;
                student.Department = dto.Department;
                student.Semester = dto.Semester;
                student.CGPA = dto.CGPA;
                student.IsActive = dto.IsActive;

                return Task.FromResult<Student?>(student);
            }
        }

        public Task<bool> DeleteStudentAsync(int id)
        {
            lock (_lock)
            {
                var student = _students.FirstOrDefault(s => s.Id == id);
                if (student == null)
                {
                    return Task.FromResult(false);
                }

                _students.Remove(student);
                return Task.FromResult(true);
            }
        }

        public Task<StudentStatsDto> GetStatisticsAsync()
        {
            lock (_lock)
            {
                int total = _students.Count;
                int active = _students.Count(s => s.IsActive);
                decimal avg = total > 0 ? Math.Round(_students.Average(s => s.CGPA), 2) : 0;
                decimal max = total > 0 ? _students.Max(s => s.CGPA) : 0;
                int depts = _students.Select(s => s.Department).Distinct().Count();

                var breakdown = _students
                    .GroupBy(s => s.Department)
                    .ToDictionary(g => g.Key, g => g.Count());

                var stats = new StudentStatsDto
                {
                    TotalStudents = total,
                    ActiveStudents = active,
                    AverageCGPA = avg,
                    HighestCGPA = max,
                    TotalDepartments = depts,
                    DepartmentBreakdown = breakdown
                };

                return Task.FromResult(stats);
            }
        }
    }
}
