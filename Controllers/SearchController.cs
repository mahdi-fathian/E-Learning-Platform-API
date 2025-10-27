using E_Learning_Platform_API.Data;
using E_Learning_Platform_API.DTOS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Learning_Platform_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SearchController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("courses")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchCourses(
            string? query = null,
            int? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? sortBy = "title",
            string? sortOrder = "asc",
            int page = 1,
            int pageSize = 10)
        {
            var coursesQuery = _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .Include(c => c.Enrollments)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(query))
            {
                coursesQuery = coursesQuery.Where(c =>
                    c.Title.Contains(query) ||
                    c.Description.Contains(query) ||
                    c.Instructor.UserName.Contains(query));
            }

            if (categoryId.HasValue)
            {
                coursesQuery = coursesQuery.Where(c => c.CategoryId == categoryId.Value);
            }

            if (minPrice.HasValue)
            {
                coursesQuery = coursesQuery.Where(c => c.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                coursesQuery = coursesQuery.Where(c => c.Price <= maxPrice.Value);
            }

            // Apply sorting
            coursesQuery = sortBy?.ToLower() switch
            {
                "price" => sortOrder == "desc"
                    ? coursesQuery.OrderByDescending(c => c.Price)
                    : coursesQuery.OrderBy(c => c.Price),
                "rating" => sortOrder == "desc"
                    ? coursesQuery.OrderByDescending(c => c.Id) // Placeholder for rating
                    : coursesQuery.OrderBy(c => c.Id),
                "enrollments" => sortOrder == "desc"
                    ? coursesQuery.OrderByDescending(c => c.Enrollments.Count)
                    : coursesQuery.OrderBy(c => c.Enrollments.Count),
                "created" => sortOrder == "desc"
                    ? coursesQuery.OrderByDescending(c => c.Id)
                    : coursesQuery.OrderBy(c => c.Id),
                _ => sortOrder == "desc"
                    ? coursesQuery.OrderByDescending(c => c.Title)
                    : coursesQuery.OrderBy(c => c.Title)
            };

            // Get total count for pagination
            var totalCount = await coursesQuery.CountAsync();

            // Apply pagination
            var courses = await coursesQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var courseDtos = courses.Select(c => new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,
                InstructorId = c.InstructorId,
                InstructorName = c.Instructor?.UserName,
                CategoryId = c.CategoryId,
                CategoryName = c.Category?.Name,
                ViewCount = c.ViewCount,
                EnrollmentCount = c.Enrollments.Count
            });

            return Ok(new
            {
                courses = courseDtos,
                pagination = new
                {
                    page,
                    pageSize,
                    totalCount,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            });
        }

        [HttpGet("categories")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchCategories(string? query = null)
        {
            var categoriesQuery = _context.Categories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                categoriesQuery = categoriesQuery.Where(c => c.Name.Contains(query));
            }

            var categories = await categoriesQuery
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    CourseCount = c.Courses.Count
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("instructors")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchInstructors(string? query = null)
        {
            var instructorsQuery = _context.Users
                .Where(u => u.Role == "Instructor")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                instructorsQuery = instructorsQuery.Where(u =>
                    u.UserName.Contains(query) ||
                    u.Email.Contains(query));
            }

            var instructors = await instructorsQuery
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email,
                    CourseCount = u.CreatedCourses.Count
                })
                .ToListAsync();

            return Ok(instructors);
        }
    }
}