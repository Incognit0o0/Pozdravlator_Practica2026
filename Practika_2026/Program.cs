using Microsoft.EntityFrameworkCore;
using Practika_2026.Data;
using Practika_2026.Models;
using Practika_2026.Services;
using System.ComponentModel.DataAnnotations;

BirthdaysLogic? service = null;

try
{
    using (var context = new ConsDbContext())
    {
        context.Database.Migrate();
    }
    service = new BirthdaysLogic(new ConsDbContext());
}
catch(Exception ex)
{
    Console.WriteLine($"Ошибка подключения к БД: {ex.Message}");
    return;
}

ShowUpcoming();
RunMenu();

void RunMenu()
{
    bool running = true;
    while (running)
    {
        Console.WriteLine("\n===== Поздравлятор =====");
        Console.WriteLine("1. Показать все ДР");
        Console.WriteLine("2. Показать ближайшие ДР");
        Console.WriteLine("3. Добавить запись");
        Console.WriteLine("4. Редактировать запись");
        Console.WriteLine("5. Удалить запись");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите пункт: ");

        var choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1": ShowAll(); break;
                case "2": ShowUpcoming(); break;
                case "3": AddPerson(); break;
                case "4": EditPerson(); break;
                case "5": DeletePerson(); break;
                case "0": running = false; break;
                default:
                    Console.WriteLine("Неверный пункт меню. Введите число от 0 до 5.");
                    break;
            }
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Ошибка базы данных: {ex.InnerException?.Message ?? ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
    }
}

void ShowAll()
{
    var people = service.GetAll();
    Console.WriteLine("\n----- Все дни рождения -----");
    if (!people.Any())
    {
        Console.WriteLine("Список пуст.");
        return;
    }
    foreach (var p in people) 
        Console.WriteLine(p.ToString());
}

void ShowUpcoming()
{
    var people = service.GetUpcoming(10);
    Console.WriteLine("\n----- Ближайшие дни рождения (10 дней) -----");
    if (!people.Any())
    {
        Console.WriteLine("Нет ближайших дней рождений.");
        return;
    }
    foreach(var p in people)
        Console.WriteLine(p.ToString());
}

void AddPerson()
{
    Console.Write("Имя: ");
    var firstName = Console.ReadLine() ?? "";

    Console.Write("Фамилия: ");
    var lastName = Console.ReadLine() ?? "";

    var birthDate = ReadDate("Дата рождения (дд.мм.гггг): ");

    Console.Write("Заметка (необязательно): ");
    var notes = Console.ReadLine();

    var person = service!.Add(firstName, lastName, birthDate, notes);
    Console.WriteLine($"Запись добавлена (ID {person.Id}).");
}

void EditPerson()
{
    var id = ReadInt("ID записи для редактирования: ");

    var existing = service!.GetById(id);
    if (existing == null)
    {
        Console.WriteLine("Запись с таким ID не найдена.");
        return;
    }

    Console.WriteLine($"Текущие данные: {existing}");
    Console.WriteLine("Введите новые значения (Enter — оставить без изменений):");

    Console.Write($"Имя [{existing.FirstName}]: ");
    var firstNameInput = Console.ReadLine();
    var firstName = string.IsNullOrWhiteSpace(firstNameInput) ? existing.FirstName : firstNameInput;

    Console.Write($"Фамилия [{existing.LastName}]: ");
    var lastNameInput = Console.ReadLine();
    var lastName = string.IsNullOrWhiteSpace(lastNameInput) ? existing.LastName : lastNameInput;

    Console.Write($"Дата рождения [{existing.BirthDate:dd.MM.yyyy}] (Enter — оставить, или введите новую): ");
    var dateInput = Console.ReadLine();
    DateTime birthDate;
    if (string.IsNullOrWhiteSpace(dateInput))
    {
        birthDate = existing.BirthDate;
    }
    else if (!DateTime.TryParse(dateInput, out birthDate))
    {
        Console.WriteLine("Некорректный формат даты. Изменения отменены.");
        return;
    }

    Console.Write($"Заметка [{existing.Notes}]: ");
    var notesInput = Console.ReadLine();
    var notes = string.IsNullOrWhiteSpace(notesInput) ? existing.Notes : notesInput;

    var success = service.Update(id, firstName, lastName, birthDate, notes);
    Console.WriteLine(success ? "Запись обновлена." : "Запись не найдена.");
}

void DeletePerson()
{
    var id = ReadInt("ID записи для удаления: ");

    var existing = service!.GetById(id);
    if (existing == null)
    {
        Console.WriteLine("Запись с таким ID не найдена.");
        return;
    }

    Console.Write($"Удалить {existing.FirstName} {existing.LastName}? (да/нет): ");
    var confirm = Console.ReadLine()?.Trim().ToLower();
    if (confirm != "да" && confirm != "y" && confirm != "yes")
    {
        Console.WriteLine("Удаление отменено.");
        return;
    }

    var success = service.Remove(id);
    Console.WriteLine(success ? "Запись удалена." : "Запись не найдена.");
}

DateTime ReadDate(string d)
{
    while (true)
    {
        Console.Write(d);
        var input = Console.ReadLine();
        if (DateTime.TryParse(input, out var date))
            return date;

        Console.WriteLine("Некорректный формат даты. Пример: 15.03.2006");
    }
}

int ReadInt(string i)
{
    while (true)
    {
        Console.Write(i);
        var input = Console.ReadLine();
        if (int.TryParse(input, out var value))
            return value;

        Console.WriteLine("Введите целое число.");
    }
}