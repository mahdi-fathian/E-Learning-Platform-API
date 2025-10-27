using E_Learning_Platform_API.Data;
using E_Learning_Platform_API.DTOS;
using E_Learning_Platform_API.Entities;
using E_Learning_Platform_API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace E_Learning_Platform_API.Services
{
    public class CourseService : ICourseService
    {
        private readonly IRepository<Course> _courseRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IViewCountService _viewCountService;

        public CourseService(
            IRepository<Course> courseRepository,
            IRepository<Category> categoryRepository,
            IRepository<User> userRepository,
            IViewCountService viewCountService)
        {
            _courseRepository = courseRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
            _viewCountService = viewCountService;
        }

        public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
        {
            var courses = await _courseRepository.GetAllAsync();
            return courses.Select(c => MapToDto(c));
        }

        public async Task<CourseDto> GetCourseByIdAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            return course != null ? MapToDto(course) : null;
        }

        public async Task<IEnumerable<CourseDto>> GetCoursesByCategoryAsync(int categoryId)
        {
            var courses = await _courseRepository.GetAllAsync();
            return courses.Where(c => c.CategoryId == categoryId).Select(c => MapToDto(c));
        }

        public async Task<IEnumerable<CourseDto>> GetCoursesByInstructorAsync(int instructorId)
        {
            var courses = await _courseRepository.GetAllAsync();
            return courses.Where(c => c.InstructorId == instructorId).Select(c => MapToDto(c));
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto, int instructorId)
        {
            var category = await _categoryRepository.GetByIdAsync(createCourseDto.CategoryId);
            if (category == null) throw new ArgumentException("Invalid category ID");

            var instructor = await _userRepository.GetByIdAsync(instructorId);
            if (instructor == null) throw new ArgumentException("Invalid instructor ID");

            var course = new Course
            {
                Title = createCourseDto.Title,
                Description = createCourseDto.Description,
                Price = createCourseDto.Price,
                InstructorId = instructorId,
                CategoryId = createCourseDto.CategoryId
            };

            await _courseRepository.AddAsync(course);

            return MapToDto(course);
        }

        public async Task<CourseDto> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto, int instructorId)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return null;

            if (course.InstructorId != instructorId) throw new UnauthorizedAccessException("You can only update your own courses");

            var category = await _categoryRepository.GetByIdAsync(updateCourseDto.CategoryId);
            if (category == null) throw new ArgumentException("Invalid category ID");

            course.Title = updateCourseDto.Title;
            course.Description = updateCourseDto.Description;
            course.Price = updateCourseDto.Price;
            course.CategoryId = updateCourseDto.CategoryId;

            await _courseRepository.UpdateAsync(course);

            return MapToDto(course);
        }

        public async Task<bool> DeleteCourseAsync(int id, int instructorId)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return false;

            if (course.InstructorId != instructorId) throw new UnauthorizedAccessException("You can only delete your own courses");

            await _courseRepository.DeleteAsync(id);
            return true;
        }

        public Task IncrementViewCountAsync(int courseId)
        {
            _viewCountService.IncrementViewCount(courseId);
            return Task.CompletedTask;
        }

        private CourseDto MapToDto(Course course)
        {
            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                InstructorId = course.InstructorId,
                InstructorName = course.Instructor?.UserName,
                CategoryId = course.CategoryId,
                CategoryName = course.Category?.Name,
                ViewCount = _viewCountService.GetViewCount(course.Id),
                EnrollmentCount = course.Enrollments.Count
            };
        }
    }
}