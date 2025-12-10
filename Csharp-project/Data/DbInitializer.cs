using Csharp_project.Models;
using System.Security.Cryptography;
using System.Text;

namespace Csharp_project.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Проверяем, есть ли уже данные
            if (context.Users.Any())
            {
                return; // База данных уже инициализирована
            }

            // Создаем пользователей
            var users = new User[]
            {
                new User { Login = "Пушкин", Email = "pushkin@example.com", Password = HashPassword("123456"), IsDeleted = false },
                new User { Login = "Толстой", Email = "tolstoy@example.com", Password = HashPassword("123456"), IsDeleted = false },
                new User { Login = "Достоевский", Email = "dostoevsky@example.com", Password = HashPassword("123456"), IsDeleted = false },
                new User { Login = "Чехов", Email = "chekhov@example.com", Password = HashPassword("123456"), IsDeleted = false },
                new User { Login = "Гоголь", Email = "gogol@example.com", Password = HashPassword("123456"), IsDeleted = false }
            };

            context.Users.AddRange(users);
            context.SaveChanges();

            // Создаем произведения
            var works = new Work[]
            {
                new Work
                {
                    Title = "Евгений Онегин",
                    Genre = Genre.Romance,
                    Content = GenerateLongText("Евгений Онегин - роман в стихах, написанный Александром Пушкиным. Это одно из самых значительных произведений русской литературы. Роман повествует о жизни Евгения Онегина, молодого аристократа, который скучает от жизни в светском обществе. Он переезжает в деревню, где знакомится с Татьяной Лариной, которая влюбляется в него. Онегин отвергает её любовь, что приводит к трагическим последствиям. "),
                    PublicationDate = DateTime.Now.AddDays(-30),
                    AuthorId = users[0].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Война и мир",
                    Genre = Genre.History,
                    Content = GenerateLongText("Война и мир - эпический роман Льва Толстого, описывающий русское общество в эпоху наполеоновских войн. Роман охватывает период с 1805 по 1820 год и рассказывает о нескольких дворянских семьях. Главные герои - Пьер Безухов, Андрей Болконский, Наташа Ростова и другие. Произведение сочетает исторические события с личными драмами персонажей, создавая масштабную картину жизни того времени. "),
                    PublicationDate = DateTime.Now.AddDays(-25),
                    AuthorId = users[1].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Преступление и наказание",
                    Genre = Genre.Thriller,
                    Content = GenerateLongText("Преступление и наказание - роман Фёдора Достоевского о бывшем студенте Родионе Раскольникове, который решается на убийство старухи-процентщицы. Раскольников считает, что некоторые люди имеют право преступать моральные законы ради высших целей. Однако после преступления его мучает совесть, и он постепенно приходит к раскаянию. Роман исследует вопросы морали, вины и искупления. "),
                    PublicationDate = DateTime.Now.AddDays(-20),
                    AuthorId = users[2].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Вишнёвый сад",
                    Genre = Genre.Drama,
                    Content = GenerateLongText("Вишнёвый сад - пьеса Антона Чехова о семье Раневских, которая вынуждена продать своё имение с вишнёвым садом из-за долгов. Пьеса символизирует уход старого дворянского уклада и приход новой эпохи. Персонажи по-разному реагируют на неизбежные перемены: кто-то ностальгирует по прошлому, кто-то смотрит в будущее. Произведение наполнено грустью и надеждой одновременно. "),
                    PublicationDate = DateTime.Now.AddDays(-15),
                    AuthorId = users[3].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Мёртвые души",
                    Genre = Genre.Comedy,
                    Content = GenerateLongText("Мёртвые души - поэма Николая Гоголя о Павле Чичикове, который путешествует по России, скупая у помещиков мёртвые души (умерших крепостных крестьян). Чичиков планирует использовать эти души для получения ссуды. В ходе путешествия он встречает различных помещиков, каждый из которых представляет определённый тип русского характера. Произведение сатирически изображает российское общество того времени. "),
                    PublicationDate = DateTime.Now.AddDays(-10),
                    AuthorId = users[4].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Капитанская дочка",
                    Genre = Genre.History,
                    Content = GenerateLongText("Капитанская дочка - исторический роман Александра Пушкина о событиях крестьянского восстания под предводительством Емельяна Пугачёва. Главный герой Пётр Гринёв отправляется на службу в крепость, где влюбляется в дочь коменданта Машу Миронову. Во время восстания Гринёв оказывается между долгом и чувствами. Роман показывает человечность и милосердие даже в жестокие времена. "),
                    PublicationDate = DateTime.Now.AddDays(-5),
                    AuthorId = users[0].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Анна Каренина",
                    Genre = Genre.Romance,
                    Content = GenerateLongText("Анна Каренина - роман Льва Толстого о замужней женщине, которая влюбляется в молодого офицера Вронского. Анна бросает мужа и сына ради новой любви, но общество отвергает её. Роман параллельно рассказывает историю Левина, который ищет смысл жизни в сельском труде. Произведение исследует вопросы любви, брака, семьи и морали в обществе. "),
                    PublicationDate = DateTime.Now.AddDays(-8),
                    AuthorId = users[1].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Идиот",
                    Genre = Genre.Drama,
                    Content = GenerateLongText("Идиот - роман Фёдора Достоевского о князе Мышкине, который возвращается в Россию после лечения в швейцарской клинике. Мышкин - человек необычайной доброты и наивности, который пытается помочь окружающим его людям. Однако его доброта сталкивается с жестокостью и эгоизмом общества. Роман исследует противоречия между идеалом и реальностью. "),
                    PublicationDate = DateTime.Now.AddDays(-12),
                    AuthorId = users[2].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Дама с собачкой",
                    Genre = Genre.Romance,
                    Content = GenerateLongText("Дама с собачкой - рассказ Антона Чехова о случайной встрече на курорте между замужней Анной Сергеевной и женатым Дмитрием Гуровым. Между ними возникает роман, который перерастает в глубокое чувство. Оба понимают, что их отношения обречены, но не могут расстаться. Рассказ показывает, как любовь может изменить человека, даже если она не может быть реализована. "),
                    PublicationDate = DateTime.Now.AddDays(-18),
                    AuthorId = users[3].Id,
                    Rating = 0
                },
                new Work
                {
                    Title = "Ревизор",
                    Genre = Genre.Comedy,
                    Content = GenerateLongText("Ревизор - комедия Николая Гоголя о провинциальном городе, жители которого узнают о приезде ревизора из Петербурга. В город приезжает Хлестаков, мелкий чиновник, которого по ошибке принимают за ревизора. Все чиновники пытаются подкупить его, а Хлестаков с удовольствием принимает взятки. Комедия сатирически изображает коррупцию и взяточничество в российской провинции. "),
                    PublicationDate = DateTime.Now.AddDays(-22),
                    AuthorId = users[4].Id,
                    Rating = 0
                }
            };

            context.Works.AddRange(works);
            context.SaveChanges();

            // Создаем комментарии
            var comments = new Comment[]
            {
                new Comment { Text = "Отличное произведение! Очень понравилось.", CreatedDate = DateTime.Now.AddDays(-28), UserId = users[1].Id, WorkId = works[0].Id },
                new Comment { Text = "Классика русской литературы. Обязательно к прочтению.", CreatedDate = DateTime.Now.AddDays(-23), UserId = users[2].Id, WorkId = works[1].Id },
                new Comment { Text = "Глубокий психологический роман. Рекомендую!", CreatedDate = DateTime.Now.AddDays(-18), UserId = users[0].Id, WorkId = works[2].Id },
                new Comment { Text = "Трогательная история о любви и потерях.", CreatedDate = DateTime.Now.AddDays(-13), UserId = users[4].Id, WorkId = works[3].Id },
                new Comment { Text = "Остроумная сатира. Читается на одном дыхании.", CreatedDate = DateTime.Now.AddDays(-8), UserId = users[3].Id, WorkId = works[4].Id }
            };

            context.Comments.AddRange(comments);
            context.SaveChanges();

            // Создаем рейтинги
            var ratings = new Rating[]
            {
                new Rating { Value = 95, CreatedDate = DateTime.Now.AddDays(-28), UserId = users[1].Id, WorkId = works[0].Id },
                new Rating { Value = 98, CreatedDate = DateTime.Now.AddDays(-27), UserId = users[2].Id, WorkId = works[0].Id },
                new Rating { Value = 92, CreatedDate = DateTime.Now.AddDays(-26), UserId = users[3].Id, WorkId = works[0].Id },
                new Rating { Value = 100, CreatedDate = DateTime.Now.AddDays(-23), UserId = users[0].Id, WorkId = works[1].Id },
                new Rating { Value = 97, CreatedDate = DateTime.Now.AddDays(-22), UserId = users[2].Id, WorkId = works[1].Id },
                new Rating { Value = 96, CreatedDate = DateTime.Now.AddDays(-21), UserId = users[4].Id, WorkId = works[1].Id },
                new Rating { Value = 99, CreatedDate = DateTime.Now.AddDays(-18), UserId = users[1].Id, WorkId = works[2].Id },
                new Rating { Value = 94, CreatedDate = DateTime.Now.AddDays(-17), UserId = users[3].Id, WorkId = works[2].Id },
                new Rating { Value = 88, CreatedDate = DateTime.Now.AddDays(-13), UserId = users[0].Id, WorkId = works[3].Id },
                new Rating { Value = 90, CreatedDate = DateTime.Now.AddDays(-12), UserId = users[2].Id, WorkId = works[3].Id },
                new Rating { Value = 85, CreatedDate = DateTime.Now.AddDays(-8), UserId = users[1].Id, WorkId = works[4].Id },
                new Rating { Value = 87, CreatedDate = DateTime.Now.AddDays(-7), UserId = users[3].Id, WorkId = works[4].Id }
            };

            context.Ratings.AddRange(ratings);
            context.SaveChanges();

            // Обновляем рейтинги произведений
            foreach (var work in works)
            {
                var workRatings = context.Ratings.Where(r => r.WorkId == work.Id).ToList();
                if (workRatings.Any())
                {
                    work.Rating = workRatings.Average(r => r.Value);
                }
            }
            context.SaveChanges();
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private static string GenerateLongText(string baseText)
        {
            // Генерируем длинный текст для демонстрации пагинации
            var result = new StringBuilder();
            for (int i = 0; i < 100; i++)
            {
                result.Append(baseText);
            }
            return result.ToString();
        }
    }
}

