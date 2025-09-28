
namespace Cinema
{
    public class Movie
    {
        // ПРИВАТНІ ПОЛЯ
        private string title;
        private int duration;
        private double rate;
        private bool isInTheaters;
        private DateTime releaseDate;
        private GenreType genre;

        // АВТОВЛАСТИВІСТЬ
        public string Director { get; set; }

        public string Title
        {
            get => title;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 3)
                    throw new ArgumentException("Назва повинна містити мінімум 3 символи!");
                title = value;
            }
        }

        public int Duration
        {
            get => duration;
            set
            {
                if (value < 30 || value > 300)
                    throw new ArgumentException("Тривалість повинна бути від 30 до 300 хвилин!");
                duration = value;
            }
        }

        public double Rate
        {
            get => rate;
            set
            {
                if (value < 0 || value > 10)
                    throw new ArgumentException("Рейтинг повинен бути в діапазоні 0–10!");
                rate = value;
            }
        }

        public bool IsInTheaters
        {
            get => isInTheaters;
            set => isInTheaters = value;
        }

        public DateTime ReleaseDate
        {
            get => releaseDate;
            set
            {
                if (value.Year < 1900 || value > DateTime.Now.AddYears(5))
                    throw new ArgumentException("Некоректна дата виходу!");
                releaseDate = value;
            }
        }

        public GenreType Genre
        {
            get => genre;
            set => genre = value;
        }

        // ВИВІД
        public void DisplaySimple(int number)
        {
            Console.WriteLine($"{number}. {Title} | {Duration} хв | Рейтинг: {Rate} | {(IsInTheaters ? "У прокаті" : "Не в прокаті")} | {ReleaseDate:dd.MM.yyyy} | {Genre} | {Director}");
        }

        // ОНОВЛЕННЯ РЕЙТИНГУ
        public void SetRate(double newRate)
        {
            ValidateRate(newRate);
            Rate = newRate;
        }

        // ЗМІНА СТАТУСУ ПРОКАТУ
        public void InTheatre(bool status)
        {
            isInTheaters = status;
        }

        // Private МЕТОД
        private void ValidateRate(double value)
        {
            if (value < 0 || value > 10)
                throw new ArgumentException("Рейтинг повинен бути в межах 0–10.");
        }

        // ПЕРЕВІРКА РЕЖИСЕР
        public static bool ValidateDirector(string director)
        {
            if (string.IsNullOrWhiteSpace(director) || director.Length < 3)
                return false;

            foreach (char c in director)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '.')
                    return false;
            }
            return true;
        }
    }
}
