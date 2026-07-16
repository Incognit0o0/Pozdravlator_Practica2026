using System.ComponentModel.DataAnnotations;

namespace Practika_2026.Models;

public class Person
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; }

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; }
    public DateTime BirthDate { get; set; }

    [MaxLength(300)]
    public string? Notes { get; set; }

    public int Age
    {
        get
        {
            var today = DateTime.Today;
            var age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }

    public int DaysUntilNextBirthday
    {
        get
        {
            var today = DateTime.Today;
            var nextBirthday = new DateTime(today.Year, BirthDate.Month, BirthDate.Day);
            if (nextBirthday < today)
            {
                nextBirthday = nextBirthday.AddYears(1);
            }
            return (nextBirthday - today).Days;
        }
    }

    public bool IsToday => DaysUntilNextBirthday == 0;
    public int UpcomingAge => Age + (IsToday ? 0 : 1);

    public override string ToString()
    {
        var noteText = string.IsNullOrWhiteSpace(Notes) ? "" : $" [{Notes}]";
        var when = IsToday ? "СЕГОДНЯ!" : $"через {DaysUntilNextBirthday} дней";
        return $"{Id,3}. {FirstName} {LastName} — {BirthDate:dd.MM.yyyy} " +
               $"({when}, исполнится {UpcomingAge}){noteText}";
    }
}
