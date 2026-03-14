using AliceTrainingSystem.Models;

namespace AliceTrainingSystem.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new AppUser
                {
                    FullName = "Admin User",
                    Email = "admin@alice.local",
                    PasswordHash = PasswordHasher.Hash("Admin123!"),
                    IsAdmin = true
                },
                new AppUser
                {
                    FullName = "Learner User",
                    Email = "learner@alice.local",
                    PasswordHash = PasswordHasher.Hash("Learner123!"),
                    IsAdmin = false
                });
            db.SaveChanges();
        }

        if (db.Courses.Any())
        {
            return;
        }

        var course1 = new Course
        {
            Title = "Introduction to ModCo",
            Slug = "introduction-to-modco",
            Summary = "A practical introduction to modified coinsurance fundamentals, collateral mechanics, and why the structure is commonly used.",
            HeroText = "Featured course",
            SortOrder = 1,
            IsPublished = true
        };

        var course2 = new Course
        {
            Title = "Collateral and Security Structures",
            Slug = "collateral-and-security-structures",
            Summary = "Understand trust structures, collateral arrangements, and the role they play in reinsurance training.",
            HeroText = "Popular course",
            SortOrder = 2,
            IsPublished = true
        };

        db.Courses.AddRange(course1, course2);
        db.SaveChanges();

        var mod1 = new Module { CourseId = course1.Id, Title = "Module 1", Summary = "Foundations and rationale.", SortOrder = 1 };
        var mod2 = new Module { CourseId = course1.Id, Title = "Module 2", Summary = "Collateral mechanics and oversight.", SortOrder = 2 };
        var mod3 = new Module { CourseId = course2.Id, Title = "Module 1", Summary = "Security structures overview.", SortOrder = 1 };

        db.Modules.AddRange(mod1, mod2, mod3);
        db.SaveChanges();

        db.Lessons.AddRange(
            new Lesson
            {
                ModuleId = mod1.Id,
                Title = "Why ModCo matters",
                Summary = "An overview of why ModCo is used and what commercial objectives it serves.",
                ContentHtml = "<p>Modified coinsurance allows a cedant to reinsure liabilities while retaining legal ownership of supporting assets. This can reduce operational complexity while preserving economic alignment between assets and liabilities.</p><p>In practice, this structure often appears in asset-intensive transactions where collateral strength, reporting clarity, and governance discipline all matter.</p>",
                VideoUrl = "https://www.youtube.com/embed/dQw4w9WgXcQ",
                SortOrder = 1
            },
            new Lesson
            {
                ModuleId = mod1.Id,
                Title = "Commercial motivations",
                Summary = "How ModCo can support capital, risk transfer, and asset strategy.",
                ContentHtml = "<p>Commercial motivations often include risk transfer objectives, improved balance sheet management, and the ability to keep assets in place while sharing economics with a reinsurer.</p>",
                SortOrder = 2
            },
            new Lesson
            {
                ModuleId = mod2.Id,
                Title = "Why collateral is required",
                Summary = "The role of collateral in protecting policyholders and managing counterparty exposure.",
                ContentHtml = "<p>Collateral helps secure obligations and can support trust-based structures that increase confidence in recoverability. It is central to the operating model for many offshore and cross-border transactions.</p>",
                SortOrder = 1
            },
            new Lesson
            {
                ModuleId = mod2.Id,
                Title = "Governance and monitoring",
                Summary = "Monitoring asset quality, collateral sufficiency, and reporting cadence.",
                ContentHtml = "<p>Strong governance requires clear reporting lines, periodic monitoring, and escalation procedures where collateral quality or sufficiency changes over time.</p>",
                SortOrder = 2
            },
            new Lesson
            {
                ModuleId = mod3.Id,
                Title = "Trusts and security",
                Summary = "A primer on trusts, letters of credit, and security mechanisms.",
                ContentHtml = "<p>Security structures vary by jurisdiction, but the common theme is protection of the beneficiary through ring-fenced or otherwise protected assets.</p>",
                SortOrder = 1
            }
        );
        db.SaveChanges();

        var quiz = new CourseQuiz
        {
            CourseId = course1.Id,
            Title = "ModCo knowledge check",
            Summary = "A short quiz to confirm understanding of the key concepts covered in the course.",
            PassMarkPercent = 70,
            IsPublished = true
        };
        db.CourseQuizzes.Add(quiz);
        db.SaveChanges();

        var q1 = new QuizQuestion { CourseQuizId = quiz.Id, QuestionText = "What is a common reason for using a ModCo structure?", SortOrder = 1 };
        var q2 = new QuizQuestion { CourseQuizId = quiz.Id, QuestionText = "Why is collateral important in reinsurance structures?", SortOrder = 2 };
        var q3 = new QuizQuestion { CourseQuizId = quiz.Id, QuestionText = "What supports a strong governance framework for collateralised structures?", SortOrder = 3 };
        db.QuizQuestions.AddRange(q1, q2, q3);
        db.SaveChanges();

        db.QuizOptions.AddRange(
            new QuizOption { QuizQuestionId = q1.Id, OptionText = "To retain asset ownership while sharing liability economics", IsCorrect = true, SortOrder = 1 },
            new QuizOption { QuizQuestionId = q1.Id, OptionText = "To avoid all regulatory reporting", IsCorrect = false, SortOrder = 2 },
            new QuizOption { QuizQuestionId = q1.Id, OptionText = "To eliminate all counterparty exposure", IsCorrect = false, SortOrder = 3 },
            new QuizOption { QuizQuestionId = q1.Id, OptionText = "To remove the need for governance", IsCorrect = false, SortOrder = 4 },
            new QuizOption { QuizQuestionId = q2.Id, OptionText = "It increases marketing visibility", IsCorrect = false, SortOrder = 1 },
            new QuizOption { QuizQuestionId = q2.Id, OptionText = "It helps secure obligations and manage recoverability risk", IsCorrect = true, SortOrder = 2 },
            new QuizOption { QuizQuestionId = q2.Id, OptionText = "It guarantees profits", IsCorrect = false, SortOrder = 3 },
            new QuizOption { QuizQuestionId = q2.Id, OptionText = "It replaces the need for contracts", IsCorrect = false, SortOrder = 4 },
            new QuizOption { QuizQuestionId = q3.Id, OptionText = "No monitoring at all", IsCorrect = false, SortOrder = 1 },
            new QuizOption { QuizQuestionId = q3.Id, OptionText = "Clear reporting, periodic monitoring, and escalation procedures", IsCorrect = true, SortOrder = 2 },
            new QuizOption { QuizQuestionId = q3.Id, OptionText = "Only an annual marketing review", IsCorrect = false, SortOrder = 3 },
            new QuizOption { QuizQuestionId = q3.Id, OptionText = "Relying on verbal updates only", IsCorrect = false, SortOrder = 4 }
        );
        db.SaveChanges();

        var learner = db.Users.First(x => !x.IsAdmin);
        db.Enrollments.AddRange(
            new Enrollment { UserId = learner.Id, CourseId = course1.Id },
            new Enrollment { UserId = learner.Id, CourseId = course2.Id }
        );
        db.SaveChanges();
    }
}
