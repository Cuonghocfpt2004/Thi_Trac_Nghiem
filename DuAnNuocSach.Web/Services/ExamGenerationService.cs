using System.Text.Json;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Entities;

namespace ThiTracNghiem.Web.Services;

public interface IExamGenerationService
{
    IReadOnlyList<ExamAttemptQuestion> BuildAttemptQuestions(ExamSession session, IReadOnlyList<Question> availableQuestions);
}

public class ExamGenerationService : IExamGenerationService
{
    public IReadOnlyList<ExamAttemptQuestion> BuildAttemptQuestions(ExamSession session, IReadOnlyList<Question> availableQuestions)
    {
        if (availableQuestions.Count == 0)
        {
            throw new InvalidOperationException("Môn thi chưa có câu hỏi khả dụng để sinh đề.");
        }

        var shuffled = Shuffle(availableQuestions);
        var chosenQuestions = session.AssemblyMode switch
        {
            ExamAssemblyMode.QuestionCount => BuildByQuestionCount(session, shuffled),
            ExamAssemblyMode.TotalScore => BuildByTotalScore(session, shuffled),
            _ => throw new InvalidOperationException("Chế độ sinh đề không hợp lệ."),
        };

        return chosenQuestions
            .Select((question, index) => CreateAttemptQuestion(question, index + 1, session.RandomizeOptions))
            .ToList();
    }

    private static IReadOnlyList<Question> BuildByQuestionCount(ExamSession session, IReadOnlyList<Question> availableQuestions)
    {
        var target = session.TargetQuestionCount ?? 0;
        if (target <= 0)
        {
            throw new InvalidOperationException("Kỳ thi chưa có số câu mục tiêu hợp lệ.");
        }

        if (availableQuestions.Count < target)
        {
            throw new InvalidOperationException("Kho câu hỏi không đủ để sinh đề theo số câu yêu cầu.");
        }

        return availableQuestions.Take(target).ToList();
    }

    private static IReadOnlyList<Question> BuildByTotalScore(ExamSession session, IReadOnlyList<Question> availableQuestions)
    {
        var target = session.TargetScore ?? 0;
        if (target <= 0)
        {
            throw new InvalidOperationException("Kỳ thi chưa có tổng điểm mục tiêu hợp lệ.");
        }

        var combinations = new Dictionary<int, List<Question>>
        {
            [0] = [],
        };

        foreach (var question in availableQuestions)
        {
            var snapshot = combinations.ToList();
            foreach (var pair in snapshot)
            {
                var newScore = pair.Key + question.Points;
                if (combinations.ContainsKey(newScore))
                {
                    continue;
                }

                var newList = new List<Question>(pair.Value) { question };
                combinations[newScore] = newList;
            }

            if (combinations.ContainsKey(target))
            {
                break;
            }
        }

        if (combinations.TryGetValue(target, out var exactMatch))
        {
            return exactMatch;
        }

        var bestUnder = combinations
            .Where(x => x.Key > 0 && x.Key < target)
            .OrderByDescending(x => x.Key)
            .Select(x => x.Value)
            .FirstOrDefault();

        if (bestUnder is not null)
        {
            return bestUnder;
        }

        var bestOver = combinations
            .Where(x => x.Key > target)
            .OrderBy(x => x.Key)
            .Select(x => x.Value)
            .FirstOrDefault();

        return bestOver ?? throw new InvalidOperationException("Không thể sinh đề theo tổng điểm yêu cầu.");
    }

    private static ExamAttemptQuestion CreateAttemptQuestion(Question question, int displayOrder, bool randomizeOptions)
    {
        if (question.Type == QuestionType.MultipleChoice)
        {
            var options = question.Options
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new OptionSnapshot(x.Content, x.IsCorrect))
                .ToList();

            if (randomizeOptions)
            {
                options = Shuffle(options);
            }

            return new ExamAttemptQuestion
            {
                OriginalQuestionId = question.Id,
                DisplayOrder = displayOrder,
                Prompt = question.Content,
                Type = question.Type,
                Points = question.Points,
                Explanation = question.Explanation,
                OptionsJson = JsonSerializer.Serialize(options.Select(x => x.Content)),
                CorrectOptionIndex = options.FindIndex(x => x.IsCorrect),
            };
        }

        return new ExamAttemptQuestion
        {
            OriginalQuestionId = question.Id,
            DisplayOrder = displayOrder,
            Prompt = question.Content,
            Type = question.Type,
            Points = question.Points,
            Explanation = question.Explanation,
            CorrectTextAnswer = question.CorrectTextAnswer,
        };
    }

    private static List<T> Shuffle<T>(IReadOnlyList<T> items)
    {
        var copy = items.ToList();

        for (var index = copy.Count - 1; index > 0; index--)
        {
            var swapIndex = Random.Shared.Next(index + 1);
            (copy[index], copy[swapIndex]) = (copy[swapIndex], copy[index]);
        }

        return copy;
    }

    private sealed record OptionSnapshot(string Content, bool IsCorrect);
}
