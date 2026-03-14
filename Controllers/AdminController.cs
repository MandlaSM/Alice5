using AliceTrainingSystem.Data;
using AliceTrainingSystem.Models;
using AliceTrainingSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AliceTrainingSystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            CourseCount = await _db.Courses.CountAsync(),
            ModuleCount = await _db.Modules.CountAsync(),
            LessonCount = await _db.Lessons.CountAsync(),
            QuizCount = await _db.CourseQuizzes.CountAsync(),
            Courses = await _db.Courses
                .OrderBy(x => x.SortOrder)
                .Select(c => new CourseAdminListItemViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    ModuleCount = c.Modules.Count,
                    LessonCount = c.Modules.SelectMany(m => m.Lessons).Count(),
                    HasQuiz = _db.CourseQuizzes.Any(q => q.CourseId == c.Id)
                }).ToListAsync()
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult CreateCourse() => View(new CreateCourseViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCourse(CreateCourseViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var nextSort = await _db.Courses.Select(x => (int?)x.SortOrder).MaxAsync() ?? 0;
        _db.Courses.Add(new Course
        {
            Title = model.Title.Trim(),
            Slug = model.Slug.Trim().ToLowerInvariant(),
            Summary = model.Summary.Trim(),
            HeroText = model.HeroText.Trim(),
            SortOrder = nextSort + 1,
            IsPublished = true
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Course created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> CreateModule()
    {
        return View(new CreateModuleViewModel { Courses = await GetCourseItems() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateModule(CreateModuleViewModel model)
    {
        model.Courses = await GetCourseItems();
        if (!ModelState.IsValid) return View(model);

        var nextSort = await _db.Modules.Where(x => x.CourseId == model.CourseId).Select(x => (int?)x.SortOrder).MaxAsync() ?? 0;
        _db.Modules.Add(new Module
        {
            CourseId = model.CourseId,
            Title = model.Title.Trim(),
            Summary = model.Summary.Trim(),
            SortOrder = nextSort + 1
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Module created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> CreateLesson()
    {
        return View(new CreateLessonViewModel { Modules = await GetModuleItems() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateLesson(CreateLessonViewModel model)
    {
        model.Modules = await GetModuleItems();
        if (!ModelState.IsValid) return View(model);

        var nextSort = await _db.Lessons.Where(x => x.ModuleId == model.ModuleId).Select(x => (int?)x.SortOrder).MaxAsync() ?? 0;
        _db.Lessons.Add(new Lesson
        {
            ModuleId = model.ModuleId,
            Title = model.Title.Trim(),
            Summary = model.Summary.Trim(),
            ContentHtml = model.ContentHtml,
            VideoUrl = string.IsNullOrWhiteSpace(model.VideoUrl) ? null : model.VideoUrl.Trim(),
            SortOrder = nextSort + 1
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Lesson created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> CreateQuiz()
    {
        return View(new CreateQuizViewModel { Courses = await GetCourseItems(includeOnlyWithoutQuiz: true) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateQuiz(CreateQuizViewModel model)
    {
        model.Courses = await GetCourseItems(includeOnlyWithoutQuiz: true);
        if (!ModelState.IsValid) return View(model);

        if (await _db.CourseQuizzes.AnyAsync(x => x.CourseId == model.CourseId))
        {
            ModelState.AddModelError(nameof(model.CourseId), "That course already has a quiz.");
            return View(model);
        }

        _db.CourseQuizzes.Add(new CourseQuiz
        {
            CourseId = model.CourseId,
            Title = model.Title.Trim(),
            Summary = model.Summary.Trim(),
            PassMarkPercent = model.PassMarkPercent,
            IsPublished = true
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Quiz created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> CreateQuestion()
    {
        return View(new CreateQuestionViewModel { Quizzes = await GetQuizItems() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateQuestion(CreateQuestionViewModel model)
    {
        model.Quizzes = await GetQuizItems();
        if (!ModelState.IsValid) return View(model);

        var nextSort = await _db.QuizQuestions.Where(x => x.CourseQuizId == model.QuizId).Select(x => (int?)x.SortOrder).MaxAsync() ?? 0;
        var question = new QuizQuestion
        {
            CourseQuizId = model.QuizId,
            QuestionText = model.QuestionText.Trim(),
            SortOrder = nextSort + 1
        };
        _db.QuizQuestions.Add(question);
        await _db.SaveChangesAsync();

        var options = new[]
        {
            new QuizOption { QuizQuestionId = question.Id, OptionText = model.OptionA.Trim(), SortOrder = 1, IsCorrect = model.CorrectOptionNumber == 1 },
            new QuizOption { QuizQuestionId = question.Id, OptionText = model.OptionB.Trim(), SortOrder = 2, IsCorrect = model.CorrectOptionNumber == 2 },
            new QuizOption { QuizQuestionId = question.Id, OptionText = model.OptionC.Trim(), SortOrder = 3, IsCorrect = model.CorrectOptionNumber == 3 },
            new QuizOption { QuizQuestionId = question.Id, OptionText = model.OptionD.Trim(), SortOrder = 4, IsCorrect = model.CorrectOptionNumber == 4 }
        };
        _db.QuizOptions.AddRange(options);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Question added successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<SelectListItem>> GetCourseItems(bool includeOnlyWithoutQuiz = false)
    {
        var query = _db.Courses.OrderBy(x => x.Title).AsQueryable();
        if (includeOnlyWithoutQuiz)
        {
            query = query.Where(c => !_db.CourseQuizzes.Any(q => q.CourseId == c.Id));
        }

        return await query.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Title }).ToListAsync();
    }

    private async Task<List<SelectListItem>> GetModuleItems()
    {
        return await _db.Modules
            .Include(x => x.Course)
            .OrderBy(x => x.Course!.Title)
            .ThenBy(x => x.SortOrder)
            .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Course!.Title + " - " + m.Title })
            .ToListAsync();
    }

    private async Task<List<SelectListItem>> GetQuizItems()
    {
        return await _db.CourseQuizzes
            .Include(x => x.Course)
            .OrderBy(x => x.Course!.Title)
            .Select(q => new SelectListItem { Value = q.Id.ToString(), Text = q.Course!.Title + " - " + q.Title })
            .ToListAsync();
    }
}
