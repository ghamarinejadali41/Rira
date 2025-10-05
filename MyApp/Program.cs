using System;
using Google.Protobuf.WellKnownTypes;
using MyApp.Models;

class Program
{
    static void Main()
    {
        var repo = new PersonRepository("persons.pb");

        // --- Create ---
        repo.Add(new Person
        {
            Id = 1,
            FirstName = "Ali",
            LastName = "Ahmadi",
            NationalCode = "1234567890",
            BirthDate = Timestamp.FromDateTime(DateTime.SpecifyKind(new DateTime(1990, 5, 1), DateTimeKind.Utc))
        });

        repo.Add(new Person
        {
            Id = 2,
            FirstName = "Sara",
            LastName = "Karimi",
            NationalCode = "0987654321",
            BirthDate = Timestamp.FromDateTime(DateTime.SpecifyKind(new DateTime(1992, 7, 12), DateTimeKind.Utc))
        });

        // --- Read ---
        Console.WriteLine("All persons:");
        var all = repo.GetAll();
        foreach (var p in all.Persons)
            Console.WriteLine($"{p.Id}: {p.FirstName} {p.LastName} - {p.NationalCode}");

        // --- Update ---
        var personToUpdate = all.Persons[0];
        personToUpdate.LastName = "Kazemi";
        repo.Update(personToUpdate);
        Console.WriteLine("Updated first person:");

        all = repo.GetAll();
        foreach (var p in all.Persons)
            Console.WriteLine($"{p.Id}: {p.FirstName} {p.LastName} - {p.NationalCode}");

        // --- Delete ---
        repo.Delete(2); // حذف شخص با Id = 2
        Console.WriteLine("After deleting person with Id 2:");

        all = repo.GetAll();
        foreach (var p in all.Persons)
            Console.WriteLine($"{p.Id}: {p.FirstName} {p.LastName} - {p.NationalCode}");

        Console.ReadKey();
    }
}
