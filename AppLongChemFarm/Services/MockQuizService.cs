using AppLongChemFarm.Models;

namespace AppLongChemFarm.Services
{
    public sealed class MockQuizService : IQuizService
    {
        private readonly Dictionary<TopicId, Quiz> _quizzes;

        public MockQuizService()
        {
            _quizzes = new Dictionary<TopicId, Quiz>
            {
                // Тест составлен по инструкции «О действиях при обнаружении посторонних
                // подозрительных предметов на территории предприятия».
                [TopicId.GeneralRequirements] = new Quiz
                {
                    Topic = TopicId.GeneralRequirements,
                    Title = "Подозрительные предметы",
                    Questions = new List<QuizQuestion>
                    {
                        new()
                        {
                            Text = "Что должен сделать работник, обнаружив посторонний подозрительный предмет?",
                            Options = new()
                            {
                                "Самостоятельно осмотреть и убрать его",
                                "Немедленно сообщить руководству смены и не трогать предмет",
                                "Позвонить коллегам и попросить совета"
                            },
                            CorrectIndex = 1
                        },
                        new()
                        {
                            Text = "Разрешено ли использовать мобильный телефон вблизи обнаруженного подозрительного предмета?",
                            Options = new()
                            {
                                "Да, для вызова экстренных служб",
                                "Только если нет стационарного телефона рядом",
                                "Нет — необходимо воздержаться от использования любых средств радиосвязи"
                            },
                            CorrectIndex = 2
                        },
                        new()
                        {
                            Text = "Кому в первую очередь докладывает руководитель подразделения об обнаружении подозрительного предмета?",
                            Options = new()
                            {
                                "Напрямую в полицию",
                                "Дежурному диспетчеру и в отдел обеспечения внутреннего порядка",
                                "Генеральному директору лично"
                            },
                            CorrectIndex = 1
                        },
                    }
                },
            };
        }

        public Task<IReadOnlyList<Topic>> GetTopicsAsync()
            => Task.FromResult(TopicCatalog.All);

        public Task<Quiz?> GetQuizAsync(TopicId topic)
        {
            _quizzes.TryGetValue(topic, out var quiz);
            return Task.FromResult(quiz);
        }
    }
}
