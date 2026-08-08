using BizFlow.Application.DTOs;
using BizFlow.Application.Interfaces;
using BizFlow.Domain.Entities;
using BizFlow.Domain.Interfaces;

namespace BizFlow.Application.Services
{
    public class LearningService : ILearningService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LearningService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Learning Modules
        public async Task<IEnumerable<LearningModuleDto>> GetAllModulesAsync()
        {
            var modules = await _unitOfWork.Repository<LearningModule>().GetAllAsync();
            return modules.Select(m => MapModuleToDto(m));
        }

        public async Task<LearningModuleDto?> GetModuleByIdAsync(Guid id)
        {
            var module = await _unitOfWork.Repository<LearningModule>().GetByIdAsync(id);
            return module == null ? null : MapModuleToDto(module);
        }

        public async Task<LearningModuleDto> CreateModuleAsync(CreateLearningModuleDto createDto, Guid companyId)
        {
            var module = new LearningModule
            {
                Id = Guid.NewGuid(),
                Title = createDto.Title,
                Description = createDto.Description,
                Category = createDto.Category,
                Difficulty = createDto.DifficultyLevel,
                EstimatedDuration = createDto.EstimatedDurationMinutes,
                ThumbnailUrl = createDto.ThumbnailUrl,
                OrderIndex = createDto.OrderIndex,
                IsPublished = false,
                IsActive = true,
                CompanyId = companyId
            };

            await _unitOfWork.Repository<LearningModule>().AddAsync(module);
            await _unitOfWork.SaveChangesAsync();

            return MapModuleToDto(module);
        }

        public async Task<LearningModuleDto?> UpdateModuleAsync(Guid id, UpdateLearningModuleDto updateDto)
        {
            var module = await _unitOfWork.Repository<LearningModule>().GetByIdAsync(id);
            if (module == null) return null;

            module.Title = updateDto.Title;
            module.Description = updateDto.Description;
            module.Category = updateDto.Category;
            module.Difficulty = updateDto.DifficultyLevel;
            module.EstimatedDuration = updateDto.EstimatedDurationMinutes;
            module.ThumbnailUrl = updateDto.ThumbnailUrl;
            module.IsPublished = updateDto.IsPublished;
            module.OrderIndex = updateDto.OrderIndex;

            if (updateDto.IsPublished && module.PublishedAt == null)
            {
                module.PublishedAt = DateTime.UtcNow;
            }

            await _unitOfWork.Repository<LearningModule>().UpdateAsync(module);
            await _unitOfWork.SaveChangesAsync();

            return MapModuleToDto(module);
        }

        public async Task<bool> DeleteModuleAsync(Guid id)
        {
            var module = await _unitOfWork.Repository<LearningModule>().GetByIdAsync(id);
            if (module == null) return false;

            await _unitOfWork.Repository<LearningModule>().DeleteAsync(module);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PublishModuleAsync(Guid id)
        {
            var module = await _unitOfWork.Repository<LearningModule>().GetByIdAsync(id);
            if (module == null) return false;

            module.IsPublished = true;
            module.PublishedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<LearningModule>().UpdateAsync(module);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnpublishModuleAsync(Guid id)
        {
            var module = await _unitOfWork.Repository<LearningModule>().GetByIdAsync(id);
            if (module == null) return false;

            module.IsPublished = false;

            await _unitOfWork.Repository<LearningModule>().UpdateAsync(module);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Learning Content
        public async Task<IEnumerable<LearningContentDto>> GetModuleContentsAsync(Guid moduleId)
        {
            var contents = await _unitOfWork.Repository<LearningContent>().FindAsync(c => c.LearningModuleId == moduleId);
            return contents.Select(c => MapContentToDto(c));
        }

        public async Task<LearningContentDto?> GetContentByIdAsync(Guid id)
        {
            var content = await _unitOfWork.Repository<LearningContent>().GetByIdAsync(id);
            return content == null ? null : MapContentToDto(content);
        }

        public async Task<LearningContentDto> CreateContentAsync(LearningContentDto createDto, Guid companyId)
        {
            var content = new LearningContent
            {
                Id = Guid.NewGuid(),
                Title = createDto.Title,
                ContentType = createDto.ContentType,
                OrderIndex = createDto.OrderIndex,
                IsRequired = createDto.IsRequired,
                LearningModuleId = createDto.LearningModuleId,
                IsActive = true,
                CompanyId = companyId
            };

            await _unitOfWork.Repository<LearningContent>().AddAsync(content);
            await _unitOfWork.SaveChangesAsync();

            return MapContentToDto(content);
        }

        public async Task<LearningContentDto?> UpdateContentAsync(Guid id, LearningContentDto updateDto)
        {
            var content = await _unitOfWork.Repository<LearningContent>().GetByIdAsync(id);
            if (content == null) return null;

            content.Title = updateDto.Title;
            content.ContentType = updateDto.ContentType;
            content.OrderIndex = updateDto.OrderIndex;
            content.IsRequired = updateDto.IsRequired;

            await _unitOfWork.Repository<LearningContent>().UpdateAsync(content);
            await _unitOfWork.SaveChangesAsync();

            return MapContentToDto(content);
        }

        public async Task<bool> DeleteContentAsync(Guid id)
        {
            var content = await _unitOfWork.Repository<LearningContent>().GetByIdAsync(id);
            if (content == null) return false;

            await _unitOfWork.Repository<LearningContent>().DeleteAsync(content);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Quizzes
        public async Task<IEnumerable<QuizDto>> GetModuleQuizzesAsync(Guid moduleId)
        {
            var quizzes = await _unitOfWork.Repository<Quiz>().FindAsync(q => q.LearningModuleId == moduleId);
            return quizzes.Select(q => MapQuizToDto(q));
        }

        public async Task<QuizDto?> GetQuizByIdAsync(Guid id)
        {
            var quiz = await _unitOfWork.Repository<Quiz>().GetByIdAsync(id);
            return quiz == null ? null : MapQuizToDto(quiz);
        }

        public async Task<QuizDto> CreateQuizAsync(QuizDto createDto, Guid companyId)
        {
            var quiz = new Quiz
            {
                Id = Guid.NewGuid(),
                Title = createDto.Title,
                Description = createDto.Description,
                TimeLimit = createDto.TimeLimitMinutes,
                PassingScore = createDto.PassingScore,
                AttemptsAllowed = createDto.MaxAttempts,
                RandomizeQuestions = createDto.ShuffleQuestions,
                IsActive = true,
                IsRequired = true,
                LearningModuleId = createDto.LearningModuleId,
                CompanyId = companyId
            };

            await _unitOfWork.Repository<Quiz>().AddAsync(quiz);
            await _unitOfWork.SaveChangesAsync();

            return MapQuizToDto(quiz);
        }

        public async Task<QuizDto?> UpdateQuizAsync(Guid id, QuizDto updateDto)
        {
            var quiz = await _unitOfWork.Repository<Quiz>().GetByIdAsync(id);
            if (quiz == null) return null;

            quiz.Title = updateDto.Title;
            quiz.Description = updateDto.Description;
            quiz.TimeLimit = updateDto.TimeLimitMinutes;
            quiz.PassingScore = updateDto.PassingScore;
            quiz.AttemptsAllowed = updateDto.MaxAttempts;
            quiz.RandomizeQuestions = updateDto.ShuffleQuestions;

            await _unitOfWork.Repository<Quiz>().UpdateAsync(quiz);
            await _unitOfWork.SaveChangesAsync();

            return MapQuizToDto(quiz);
        }

        public async Task<bool> DeleteQuizAsync(Guid id)
        {
            var quiz = await _unitOfWork.Repository<Quiz>().GetByIdAsync(id);
            if (quiz == null) return false;

            await _unitOfWork.Repository<Quiz>().DeleteAsync(quiz);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PublishQuizAsync(Guid id)
        {
            var quiz = await _unitOfWork.Repository<Quiz>().GetByIdAsync(id);
            if (quiz == null) return false;

            quiz.IsActive = true;

            await _unitOfWork.Repository<Quiz>().UpdateAsync(quiz);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Quiz Questions
        public async Task<IEnumerable<QuizQuestionDto>> GetQuizQuestionsAsync(Guid quizId)
        {
            var questions = await _unitOfWork.Repository<QuizQuestion>().FindAsync(q => q.QuizId == quizId);
            return questions.Select(q => MapQuestionToDto(q));
        }

        public async Task<QuizQuestionDto> AddQuestionAsync(Guid quizId, QuizQuestionDto questionDto)
        {
            var question = new QuizQuestion
            {
                Id = Guid.NewGuid(),
                QuestionText = questionDto.QuestionText,
                QuestionType = questionDto.QuestionType,
                Points = questionDto.Points,
                OrderIndex = questionDto.OrderIndex,
                Explanation = questionDto.Explanation,
                QuizId = quizId,
                IsActive = true
            };

            await _unitOfWork.Repository<QuizQuestion>().AddAsync(question);

            // Add answers
            foreach (var answerDto in questionDto.Answers)
            {
                var answer = new QuizAnswer
                {
                    Id = Guid.NewGuid(),
                    AnswerText = answerDto.AnswerText,
                    IsCorrect = answerDto.IsCorrect,
                    OrderIndex = answerDto.OrderIndex,
                    QuizQuestionId = question.Id,
                    IsActive = true
                };
                await _unitOfWork.Repository<QuizAnswer>().AddAsync(answer);
            }

            await _unitOfWork.SaveChangesAsync();
            return MapQuestionToDto(question);
        }

        public async Task<QuizQuestionDto?> UpdateQuestionAsync(Guid id, QuizQuestionDto questionDto)
        {
            var question = await _unitOfWork.Repository<QuizQuestion>().GetByIdAsync(id);
            if (question == null) return null;

            question.QuestionText = questionDto.QuestionText;
            question.QuestionType = questionDto.QuestionType;
            question.Points = questionDto.Points;
            question.OrderIndex = questionDto.OrderIndex;
            question.Explanation = questionDto.Explanation;

            await _unitOfWork.Repository<QuizQuestion>().UpdateAsync(question);
            await _unitOfWork.SaveChangesAsync();

            return MapQuestionToDto(question);
        }

        public async Task<bool> DeleteQuestionAsync(Guid id)
        {
            var question = await _unitOfWork.Repository<QuizQuestion>().GetByIdAsync(id);
            if (question == null) return false;

            await _unitOfWork.Repository<QuizQuestion>().DeleteAsync(question);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Quiz Attempts
        public async Task<QuizAttemptDto> StartQuizAttemptAsync(Guid quizId, Guid userId)
        {
            var existingAttempts = await _unitOfWork.Repository<QuizAttempt>().FindAsync(a => a.QuizId == quizId && a.UserId == userId);
            var attemptNumber = existingAttempts.Count() + 1;

            var attempt = new QuizAttempt
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                UserId = userId,
                StartedAt = DateTime.UtcNow,
                Status = "InProgress",
                AttemptNumber = attemptNumber,
                Score = 0
            };

            await _unitOfWork.Repository<QuizAttempt>().AddAsync(attempt);
            await _unitOfWork.SaveChangesAsync();

            return MapAttemptToDto(attempt);
        }

        public async Task<QuizAttemptDto> SubmitQuizAttemptAsync(Guid attemptId, List<QuizResponseDto> responses)
        {
            var attempt = await _unitOfWork.Repository<QuizAttempt>().GetByIdAsync(attemptId);
            if (attempt == null) throw new Exception("Attempt not found");

            var quiz = await _unitOfWork.Repository<Quiz>().GetByIdAsync(attempt.QuizId);
            if (quiz == null) throw new Exception("Quiz not found");

            int totalScore = 0;

            var questions = await _unitOfWork.Repository<QuizQuestion>().FindAsync(q => q.QuizId == attempt.QuizId);

            foreach (var question in questions)
            {
                var response = responses.FirstOrDefault(r => r.QuizQuestionId == question.Id);

                if (response != null)
                {
                    var answers = await _unitOfWork.Repository<QuizAnswer>().FindAsync(a => a.QuizQuestionId == question.Id);
                    var correctAnswerIds = answers.Where(a => a.IsCorrect).Select(a => a.Id.ToString()).ToList();

                    bool isCorrect = false;
                    if (question.QuestionType == "MultipleChoice")
                    {
                        isCorrect = correctAnswerIds.All(id => response.SelectedAnswerIds.Contains(Guid.Parse(id))) &&
                                   response.SelectedAnswerIds.All(id => correctAnswerIds.Contains(id.ToString()));
                    }
                    else if (question.QuestionType == "SingleChoice")
                    {
                        isCorrect = response.SelectedAnswerIds.Count == 1 &&
                                   correctAnswerIds.Contains(response.SelectedAnswerIds.First().ToString());
                    }

                    if (isCorrect)
                    {
                        totalScore += question.Points;
                    }

                    var quizResponse = new QuizResponse
                    {
                        Id = Guid.NewGuid(),
                        QuizAttemptId = attemptId,
                        QuizQuestionId = question.Id,
                        SelectedAnswerIds = string.Join(",", response.SelectedAnswerIds),
                        TextResponse = response.TextResponse,
                        IsCorrect = isCorrect,
                        PointsEarned = isCorrect ? question.Points : 0
                    };
                    await _unitOfWork.Repository<QuizResponse>().AddAsync(quizResponse);
                }
            }

            attempt.Score = totalScore;
            attempt.IsPassed = totalScore >= (quiz.PassingScore ?? 70);
            attempt.Status = "Completed";
            attempt.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<QuizAttempt>().UpdateAsync(attempt);
            await _unitOfWork.SaveChangesAsync();

            return MapAttemptToDto(attempt);
        }

        public async Task<IEnumerable<QuizAttemptDto>> GetUserAttemptsAsync(Guid userId, Guid? quizId = null)
        {
            IEnumerable<QuizAttempt> attempts;
            if (quizId.HasValue)
            {
                attempts = await _unitOfWork.Repository<QuizAttempt>().FindAsync(a => a.UserId == userId && a.QuizId == quizId.Value);
            }
            else
            {
                attempts = await _unitOfWork.Repository<QuizAttempt>().FindAsync(a => a.UserId == userId);
            }
            return attempts.Select(a => MapAttemptToDto(a));
        }

        public async Task<QuizAttemptDto?> GetAttemptByIdAsync(Guid id)
        {
            var attempt = await _unitOfWork.Repository<QuizAttempt>().GetByIdAsync(id);
            return attempt == null ? null : MapAttemptToDto(attempt);
        }

        // Learning Progress
        public async Task<IEnumerable<LearningProgressDto>> GetUserProgressAsync(Guid userId)
        {
            var progress = await _unitOfWork.Repository<LearningProgress>().FindAsync(p => p.UserId == userId);
            return progress.Select(p => MapProgressToDto(p));
        }

        public async Task<LearningProgressDto?> GetModuleProgressAsync(Guid userId, Guid moduleId)
        {
            var progress = await _unitOfWork.Repository<LearningProgress>().FindAsync(p => p.UserId == userId && p.LearningModuleId == moduleId);
            var item = progress.FirstOrDefault();
            return item == null ? null : MapProgressToDto(item);
        }

        public async Task UpdateContentProgressAsync(Guid userId, Guid contentId, int progressPercentage)
        {
            var content = await _unitOfWork.Repository<LearningContent>().GetByIdAsync(contentId);
            if (content == null) return;

            var progress = await _unitOfWork.Repository<LearningProgress>()
                .FindAsync(p => p.UserId == userId && p.LearningModuleId == content.LearningModuleId);
            var item = progress.FirstOrDefault();

            if (item == null)
            {
                item = new LearningProgress
                {
                    UserId = userId,
                    LearningModuleId = content.LearningModuleId,
                    Status = "InProgress",
                    ProgressPercent = progressPercentage,
                    StartedAt = DateTime.UtcNow,
                    LastAccessedAt = DateTime.UtcNow,
                    IsCompleted = false,
                    CompletedContentItems = 1
                };
                await _unitOfWork.Repository<LearningProgress>().AddAsync(item);
            }
            else
            {
                item.ProgressPercent = Math.Max(item.ProgressPercent, progressPercentage);
                item.LastAccessedAt = DateTime.UtcNow;
                item.Status = item.ProgressPercent >= 100 ? "Completed" : "InProgress";
                if (item.ProgressPercent >= 100)
                {
                    item.IsCompleted = true;
                    item.CompletedAt = DateTime.UtcNow;
                }
                await _unitOfWork.Repository<LearningProgress>().UpdateAsync(item);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task CompleteModuleAsync(Guid userId, Guid moduleId)
        {
            var progress = await _unitOfWork.Repository<LearningProgress>().FindAsync(p => p.UserId == userId && p.LearningModuleId == moduleId);
            var item = progress.FirstOrDefault();

            if (item == null)
            {
                item = new LearningProgress
                {
                    UserId = userId,
                    LearningModuleId = moduleId,
                    Status = "Completed",
                    ProgressPercent = 100,
                    StartedAt = DateTime.UtcNow,
                    CompletedAt = DateTime.UtcNow,
                    IsCompleted = true
                };
                await _unitOfWork.Repository<LearningProgress>().AddAsync(item);
            }
            else
            {
                item.Status = "Completed";
                item.ProgressPercent = 100;
                item.CompletedAt = DateTime.UtcNow;
                item.IsCompleted = true;
                await _unitOfWork.Repository<LearningProgress>().UpdateAsync(item);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        // Mapping methods
        private static LearningModuleDto MapModuleToDto(LearningModule module)
        {
            return new LearningModuleDto
            {
                Id = module.Id,
                Title = module.Title,
                Description = module.Description,
                Category = module.Category,
                DifficultyLevel = module.Difficulty ?? "Beginner",
                EstimatedDurationMinutes = module.EstimatedDuration ?? 0,
                ThumbnailUrl = module.ThumbnailUrl,
                IsPublished = module.IsPublished,
                OrderIndex = module.OrderIndex ?? 0,
                PublishedAt = module.PublishedAt,
                ContentCount = module.TotalContentItems,
                QuizCount = module.Quizzes?.Count ?? 0
            };
        }

        private static LearningContentDto MapContentToDto(LearningContent content)
        {
            return new LearningContentDto
            {
                Id = content.Id,
                Title = content.Title,
                ContentType = content.ContentType ?? "Video",
                OrderIndex = content.OrderIndex ?? 0,
                IsRequired = content.IsRequired,
                LearningModuleId = content.LearningModuleId
            };
        }

        private static QuizDto MapQuizToDto(Quiz quiz)
        {
            return new QuizDto
            {
                Id = quiz.Id,
                Title = quiz.Title,
                Description = quiz.Description,
                TimeLimitMinutes = quiz.TimeLimit ?? 0,
                PassingScore = (int)(quiz.PassingScore ?? 70),
                MaxAttempts = quiz.AttemptsAllowed ?? 1,
                ShuffleQuestions = quiz.RandomizeQuestions,
                IsPublished = quiz.IsActive,
                LearningModuleId = quiz.LearningModuleId,
                QuestionCount = quiz.TotalQuestions
            };
        }

        private static QuizQuestionDto MapQuestionToDto(QuizQuestion question)
        {
            return new QuizQuestionDto
            {
                Id = question.Id,
                QuestionText = question.QuestionText,
                QuestionType = question.QuestionType ?? "MultipleChoice",
                Points = question.Points,
                OrderIndex = question.OrderIndex ?? 0,
                Explanation = question.Explanation,
                Answers = question.Answers?.Select(a => new QuizAnswerDto
                {
                    Id = a.Id,
                    AnswerText = a.AnswerText,
                    IsCorrect = a.IsCorrect,
                    OrderIndex = a.OrderIndex ?? 0
                }).ToList() ?? new List<QuizAnswerDto>()
            };
        }

        private static QuizAttemptDto MapAttemptToDto(QuizAttempt attempt)
        {
            return new QuizAttemptDto
            {
                Id = attempt.Id,
                QuizId = attempt.QuizId,
                QuizTitle = attempt.Quiz?.Title ?? string.Empty,
                StartedAt = attempt.StartedAt,
                CompletedAt = attempt.CompletedAt,
                Score = attempt.Score,
                TotalPoints = attempt.Quiz?.TotalPoints ?? 0,
                IsPassed = attempt.IsPassed,
                AttemptNumber = attempt.AttemptNumber,
                Status = attempt.Status ?? "InProgress"
            };
        }

        private static LearningProgressDto MapProgressToDto(LearningProgress progress)
        {
            return new LearningProgressDto
            {
                Id = progress.Id,
                LearningModuleId = progress.LearningModuleId,
                ModuleTitle = progress.LearningModule?.Title ?? string.Empty,
                Status = progress.Status ?? "NotStarted",
                ProgressPercentage = progress.ProgressPercent,
                StartedAt = progress.StartedAt,
                CompletedAt = progress.CompletedAt,
                TimeSpentMinutes = progress.TimeSpent
            };
        }
    }
}
