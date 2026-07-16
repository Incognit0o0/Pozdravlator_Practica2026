using Microsoft.EntityFrameworkCore;
using Practika_2026.Data;
using Practika_2026.Models;
using System.ComponentModel.DataAnnotations;

namespace Practika_2026.Services;

public class BirthdaysLogic
{
    private readonly ConsDbContext _context;
    private const int daysPeriod = 10;

    public BirthdaysLogic(ConsDbContext context)
    {
        _context = context;
    }

    public List<Person> GetAll()
    {
        return _context.People
            .OrderBy(p => p.BirthDate.Month)
            .ThenBy(p => p.BirthDate.Day)
            .ToList();
    }

    public List<Person> GetUpcoming(int dP = daysPeriod)
    {
        return _context.People
            .AsEnumerable()
            .Where(p => p.DaysUntilNextBirthday <= dP)
            .OrderBy(p => p.DaysUntilNextBirthday)
            .ToList();
    }

    public Person? GetById(int id)
    {
        return _context.People.AsNoTracking().FirstOrDefault(p => p.Id == id);
    }

    public Person Add(string firstName, string lastName, DateTime birthDate, string? notes)
    {
        Validate(firstName, lastName, birthDate);

        var person = new Person
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            BirthDate = birthDate.Date,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };

        _context.People.Add(person);
        _context.SaveChanges();
        return person;
    }

    public bool Remove(int id)
    {
        var person = _context.People.Find(id);
        if (person == null) return false;

        _context.People.Remove(person);
        _context.SaveChanges();
        return true;
    }

    public bool Update(int id, string firstName, string lastName, DateTime birthDate, string? notes)
    {
        Validate(firstName, lastName, birthDate);

        var person = _context.People.Find(id);
        if (person == null) return false;

        person.Id = id;
        person.FirstName = firstName;
        person.LastName = lastName; 
        person.BirthDate = birthDate;
        person.Notes = notes;

        _context.SaveChanges();
        return true;
    }

    private void Validate(string firstName, string lastName, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ValidationException("Имя не может быть пустым.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ValidationException("Фамилия не может быть пустой.");

        if (firstName.Length > 50 || lastName.Length > 50)
            throw new ValidationException("Имя и фамилия не должны превышать 50 символов.");

        if (birthDate.Date > DateTime.Today)
            throw new ValidationException("Дата рождения не может быть в будущем.");

        if (birthDate.Year < 1900)
            throw new ValidationException("Дата рождения выглядит некорректной (год раньше 1900).");
    }

}
