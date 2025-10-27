using E_Learning_Platform_API.Data;
using E_Learning_Platform_API.DTOS;
using E_Learning_Platform_API.Entities;
using E_Learning_Platform_API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace E_Learning_Platform_API.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IRepository<Enrollment> _enrollmentRepository;
        private readonly IRepository<Course> _courseRepository;
        private readonly IRepository<User> _userRepository;

        public EnrollmentService(
            IRepository<Enrollment> enrollmentRepository,
            IRepository<Course> courseRepository,
            IRepository<User> userRepository)
        {
            _enrollmentRepository = enrollmentRepository;
            _courseRepository = courseRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync()
        {
            var enrollments = await _enrollmentRepository.GetAllAsync();
            return enrollments.Select(e => MapToDto(e));
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByUserAsync(int userId)
        {
            var enrollments = await _enrollmentRepository.GetAllAsync();
            return enrollments.Where(e => e.UserId == userId).Select(e => MapToDto(e));
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByCourseAsync(int courseId)
        {
            var enrollments = await _enrollmentRepository.GetAllAsync();
            return enrollments.Where(e => e.CourseId == courseId).Select(e => MapToDto(e));
        }

        public async Task<EnrollmentDto> GetEnrollmentByIdAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            return enrollment != null ? MapToDto(enrollment) : null;
        }

        public async Task<EnrollmentDto> EnrollInCourseAsync(CreateEnrollmentDto createEnrollmentDto, int userId)
        {
            var course = await _courseRepository.GetByIdAsync(createEnrollmentDto.CourseId);
            if (course == null) throw new ArgumentException("Course not found");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) throw new ArgumentException("User not found");

            // Check if already enrolled
            var existingEnrollment = await _enrollmentRepository.GetAllAsync();
            if (existingEnrollment.Any(e => e.UserId == userId && e.CourseId == createEnrollmentDto.CourseId))
            {
                throw new InvalidOperationException("User is already enrolled in this course");
            }

            var enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = createEnrollmentDto.CourseId
            };

            await _enrollmentRepository.AddAsync(enrollment);

            return MapToDto(enrollment);
        }

        public async Task<EnrollmentDto> UpdateEnrollmentAsync(int id, UpdateEnrollmentDto updateEnrollmentDto, int userId)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (enrollment == null) return null;

            if (enrollment.UserId != userId) throw new UnauthorizedAccessException("You can only update your own enrollments");

            enrollment.Status = updateEnrollmentDto.Status ?? enrollment.Status;
            enrollment.Progress = updateEnrollmentDto.Progress;

            await _enrollmentRepository.UpdateAsync(enrollment);

            return MapToDto(enrollment);
        }

        public async Task<bool> UnenrollFromCourseAsync(int courseId, int userId)
        {
            var enrollments = await _enrollmentRepository.GetAllAsync();
            var enrollment = enrollments.FirstOrDefault(e => e.UserId == userId && e.CourseId == courseId);

            if (enrollment == null) return false;

            await _enrollmentRepository.DeleteAsync(enrollment.Id);
            return true;
        }

        public async Task<bool> IsUserEnrolledAsync(int courseId, int userId)
        {
            var enrollments = await _enrollmentRepository.GetAllAsync();
            return enrollments.Any(e => e.UserId == userId && e.CourseId == courseId);
        }

        private EnrollmentDto MapToDto(Enrollment enrollment)
        {
            return new EnrollmentDto
            {
                Id = enrollment.Id,
                UserId = enrollment.UserId,
                UserName = enrollment.User?.UserName,
                CourseId = enrollment.CourseId,
                CourseTitle = enrollment.Course?.Title,
                EnrollmentDate = enrollment.EnrollmentDate,
                Status = enrollment.Status,
                Progress = enrollment.Progress
            };
        }
    }
}