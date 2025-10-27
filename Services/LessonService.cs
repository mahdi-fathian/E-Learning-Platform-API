using E_Learning_Platform_API.Data;
using E_Learning_Platform_API.DTOS;
using E_Learning_Platform_API.Entities;
using E_Learning_Platform_API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace E_Learning_Platform_API.Services
{
    public class LessonService : ILessonService
    {
        private readonly IRepository<Lesson> _lessonRepository;
        private readonly AppDbContext _context;

        public LessonService(IRepository<Lesson> lessonRepository, AppDbContext context)
        {
            _lessonRepository = lessonRepository;
            _context = context;
        }

        public async Task<IEnumerable<LessonDto>> GetLessonsByCourseAsync(int courseId)
        {
            var lessons = await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .OrderBy(l => l.Order)
                .Include(l => l.Course)
                .ToListAsync();

            return lessons.Select(l => new LessonDto
            {
                Id = l.Id,
                Title = l.Title,
                Content = l.Content,
                CourseId = l.CourseId,
                CourseTitle = l.Course?.Title,
                Order = l.Order,
                VideoUrl = l.VideoUrl,
                AttachmentUrl = l.AttachmentUrl,
                DurationMinutes = l.DurationMinutes
            });
        }

        public async Task<LessonDto?> GetLessonByIdAsync(int id)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lesson == null) return null;

            return new LessonDto
            {
                Id = lesson.Id,
                Title = lesson.Title,
                Content = lesson.Content,
                CourseId = lesson.CourseId,
                CourseTitle = lesson.Course?.Title,
                Order = lesson.Order,
                VideoUrl = lesson.VideoUrl,
                AttachmentUrl = lesson.AttachmentUrl,
                DurationMinutes = lesson.DurationMinutes
            };
        }

        public async Task<LessonDto> CreateLessonAsync(CreateLessonDto createLessonDto)
        {
            // Get the highest order for this course
            var maxOrder = await _context.Lessons
                .Where(l => l.CourseId == createLessonDto.CourseId)
                .MaxAsync(l => (int?)l.Order) ?? 0;

            var lesson = new Lesson
            {
                Title = createLessonDto.Title,
                Content = createLessonDto.Content,
                CourseId = createLessonDto.CourseId,
                Order = createLessonDto.Order > 0 ? createLessonDto.Order : maxOrder + 1,
                VideoUrl = createLessonDto.VideoUrl,
                AttachmentUrl = createLessonDto.AttachmentUrl,
                DurationMinutes = createLessonDto.DurationMinutes
            };

            await _lessonRepository.AddAsync(lesson);
            await _context.SaveChangesAsync();

            return await GetLessonByIdAsync(lesson.Id) ?? throw new InvalidOperationException("Failed to create lesson");
        }

        public async Task<LessonDto?> UpdateLessonAsync(int id, UpdateLessonDto updateLessonDto)
        {
            var lesson = await _lessonRepository.GetByIdAsync(id);
            if (lesson == null) return null;

            lesson.Title = updateLessonDto.Title;
            lesson.Content = updateLessonDto.Content;
            lesson.Order = updateLessonDto.Order;
            lesson.VideoUrl = updateLessonDto.VideoUrl;
            lesson.AttachmentUrl = updateLessonDto.AttachmentUrl;
            lesson.DurationMinutes = updateLessonDto.DurationMinutes;

            await _lessonRepository.UpdateAsync(lesson);
            await _context.SaveChangesAsync();

            return await GetLessonByIdAsync(id);
        }

        public async Task<bool> DeleteLessonAsync(int id)
        {
            var lesson = await _lessonRepository.GetByIdAsync(id);
            if (lesson == null) return false;

            await _lessonRepository.DeleteAsync(id);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ReorderLessonsAsync(int courseId, List<int> lessonIds)
        {
            var lessons = await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .ToListAsync();

            if (lessons.Count != lessonIds.Count || !lessonIds.All(id => lessons.Any(l => l.Id == id)))
                return false;

            for (int i = 0; i < lessonIds.Count; i++)
            {
                var lesson = lessons.First(l => l.Id == lessonIds[i]);
                lesson.Order = i + 1;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}