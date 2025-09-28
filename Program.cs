using Cinema;
using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        int maxobj;
        do
        {
            Console.Write("Введіть кількість фільмів (1-15): ");
        } while (!int.TryParse(Console.ReadLine(), out maxobj) || maxobj <= 0 || maxobj > 15);

        Movie[] movies = new Movie[maxobj];
        int count = 0;

        int choice;
        do
        {
            Console.WriteLine("\n--- МЕНЮ ---");
            Console.WriteLine("1 - Додати об'єкт");
            Console.WriteLine("2 - Переглянути всі об'єкти");
            Console.WriteLine("3 - Знайти об'єкт");
            Console.WriteLine("4 - Продемонструвати поведінку");
            Console.WriteLine("5 - Видалити об'єкт");
            Console.WriteLine("0 - Вийти з програми");
            Console.Write("Оберіть пункт меню: ");

            if (!int.TryParse(Console.ReadLine(), out choice)) choice = -1;

            switch (choice)
            {
                // ---------------- ДОДАТИ ----------------
                case 1:
                    if (count < maxobj)
                    {
                        try
                        {
                            Movie movie = new Movie();

                            string title;
                            do
                            {
                                Console.Write("Введіть назву фільму (мін. 3 символи): ");
                                title = Console.ReadLine() ?? "";
                            } while (title.Length < 3);
                            movie.Title = title;

                            int duration;
                            do
                            {
                                Console.Write("Введіть тривалість у хвилинах (30-300): ");
                            } while (!int.TryParse(Console.ReadLine(), out duration) || duration < 30 || duration > 300);
                            movie.Duration = duration;

                            double rate;
                            do
                            {
                                Console.Write("Введіть рейтинг (0-10): ");
                            } while (!double.TryParse(Console.ReadLine(), out rate) || rate < 0 || rate > 10);
                            movie.Rate = rate;

                            string inTheaters;
                            do
                            {
                                Console.Write("Фільм у прокаті? (y/т - так, n/н - ні): ");
                                inTheaters = (Console.ReadLine() ?? "").ToLower();
                            } while (inTheaters != "y" && inTheaters != "т" && inTheaters != "n" && inTheaters != "н");
                            movie.IsInTheaters = (inTheaters == "y" || inTheaters == "т");

                            DateTime releaseDate;
                            while (true)
                            {
                                Console.Write("Введіть дату виходу (yyyy-mm-dd): ");
                                string input = Console.ReadLine() ?? "";
                                if (DateTime.TryParse(input, out releaseDate))
                                {
                                    try
                                    {
                                        movie.ReleaseDate = releaseDate;
                                        break;
                                    }
                                    catch (ArgumentException ex)
                                    {
                                        Console.WriteLine($"Помилка: {ex.Message}");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Некоректний формат дати. Спробуйте ще раз.");
                                }
                            }


                            int genreChoice;
                            do
                            {
                                Console.WriteLine("Виберіть жанр: 0-Драма, 1-Комедія, 2-Жахи, 3-Фантастика, 4-Трилер");
                            } while (!int.TryParse(Console.ReadLine(), out genreChoice) || genreChoice < 0 || genreChoice > 4);
                            movie.Genre = (GenreType)genreChoice;

                            string director;
                            do
                            {
                                Console.Write("Введіть режисера (мінімум 3 символи, тільки літери): ");
                                director = Console.ReadLine() ?? "";
                            } while (!Movie.ValidateDirector(director));
                            movie.Director = director;

                            movies[count++] = movie;
                            Console.WriteLine("Фільм додано!");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Помилка: {ex.Message}");
                        }
                    }
                    else
                        Console.WriteLine("Масив повний!");
                    break;

                // ---------------- ПЕРЕГЛЯД ----------------
                case 2:
                    if (count == 0)
                        Console.WriteLine("Список порожній.");
                    else
                    {
                        Console.WriteLine("\n--- Список фільмів ---");
                        for (int i = 0; i < count; i++)
                        {
                            movies[i].DisplaySimple(i + 1);
                        }
                    }
                    break;

                // ---------------- ПОШУК ----------------
                case 3:
                    if (count == 0)
                    {
                        Console.WriteLine("Список порожній.");
                        break;
                    }

                    Console.WriteLine("Оберіть критерій пошуку: 1 — Назва, 2 — Жанр");
                    Console.Write("Ваш вибір: ");
                    string schoice = Console.ReadLine() ?? "";

                    bool found = false;

                    switch (schoice)
                    {
                        case "1": // НАЗВА
                            Console.Write("Введіть назву для пошуку: ");
                            string titleSearch = Console.ReadLine() ?? "";

                            for (int i = 0; i < count; i++)
                            {
                                if (string.Equals(movies[i].Title, titleSearch, StringComparison.OrdinalIgnoreCase))
                                {
                                    Console.WriteLine("Фільм знайдено:");
                                    movies[i].DisplaySimple(i + 1);
                                    found = true;
                                    break;
                                }
                            }
                            break;

                        case "2": // ЖАНР
                            Console.WriteLine("Введіть номер жанру для пошуку: 0-Драма, 1-Комедія, 2-Жахи, 3-Фантастика, 4-Трилер");
                            if (int.TryParse(Console.ReadLine(), out int genreSearch) && genreSearch >= 0 && genreSearch <= 4)
                            {
                                for (int i = 0; i < count; i++)
                                {
                                    if ((int)movies[i].Genre == genreSearch)
                                    {
                                        if (!found) Console.WriteLine("Знайдені фільми:");
                                        movies[i].DisplaySimple(i + 1);
                                        found = true;
                                    }
                                }
                            }
                            else
                                Console.WriteLine("Невірний номер жанру.");
                            break;

                        default:
                            Console.WriteLine("Невірний вибір критерію пошуку.");
                            break;
                    }

                    if (!found && (schoice == "1" || schoice == "2"))
                        Console.WriteLine("Фільм не знайдено.");
                    break;

                // ---------------- ПОВЕДІНКА ----------------
                case 4:
                    if (count == 0)
                    {
                        Console.WriteLine("Список порожній.");
                        break;
                    }
                    Console.Write($"Введіть номер фільму (1-{count}): ");
                    if (int.TryParse(Console.ReadLine(), out int id) && id >= 1 && id <= count)
                    {
                        Movie movie = movies[id - 1];
                        Console.WriteLine("1 - Оновити рейтинг, 2 - Зняти/повернути в прокат");
                        Console.Write("Виберіть дію: ");
                        if (int.TryParse(Console.ReadLine(), out int act))
                        {
                            if (act == 1)
                            {
                                double newRate;
                                do
                                {
                                    Console.Write("Введіть новий рейтинг (0-10): ");
                                } while (!double.TryParse(Console.ReadLine(), out newRate) || newRate < 0 || newRate > 10);
                                movie.SetRate(newRate);
                            }
                            else if (act == 2) movie.InTheatre(!movie.IsInTheaters);
                            else Console.WriteLine("Невірний вибір дії.");
                        }
                    }
                    else
                        Console.WriteLine("Невірний номер фільму.");
                    break;

                // ---------------- ВИДАЛЕННЯ ----------------
                case 5:
                    if (count == 0)
                    {
                        Console.WriteLine("Список порожній.");
                        break;
                    }
                    Console.Write($"Введіть номер фільму для видалення (1-{count}): ");
                    if (int.TryParse(Console.ReadLine(), out int delid) && delid >= 1 && delid <= count)
                    {
                        for (int i = delid - 1; i < count - 1; i++)
                            movies[i] = movies[i + 1];
                        movies[count - 1] = null!;
                        count--;
                        Console.WriteLine("Фільм видалено.");
                    }
                    else
                        Console.WriteLine("Невірний номер.");
                    break;

                // ---------------- ВИХІД ----------------
                case 0:
                    Console.WriteLine("Вихід.");
                    break;

                default:
                    Console.WriteLine("Невірний пункт меню.");
                    break;
            }

        } while (choice != 0);
    }
}
