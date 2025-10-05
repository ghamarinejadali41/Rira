using System;
using System.IO;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using MyApp.Models; // Namespace تولید شده توسط protoc

class PersonRepository
{
    private readonly string _filePath;

    public PersonRepository(string filePath)
    {
        _filePath = filePath;
    }

    // بارگذاری تمام داده‌ها
    private PersonList Load()
    {
        if (!File.Exists(_filePath))
            return new PersonList(); // اگر فایل نبود لیست خالی برگردان
        return PersonList.Parser.ParseFrom(File.ReadAllBytes(_filePath));
    }

    // ذخیره تمام داده‌ها
    private void Save(PersonList list)
    {
        File.WriteAllBytes(_filePath, list.ToByteArray());
    }

    // Create: اضافه کردن یک شخص
    public void Add(Person person)
    {
        var list = Load();
        list.Persons.Add(person);
        Save(list);
    }

    // Read: خواندن تمام اشخاص
    public PersonList GetAll()
    {
        return Load();
    }

    // Update: بروزرسانی شخص با Id مشخص
    public void Update(Person updatedPerson)
    {
        var list = Load();
        var person = list.Persons.FirstOrDefault(p => p.Id == updatedPerson.Id);
        if (person != null)
        {
            person.FirstName = updatedPerson.FirstName;
            person.LastName = updatedPerson.LastName;
            person.NationalCode = updatedPerson.NationalCode;
            person.BirthDate = updatedPerson.BirthDate;
            Save(list);
        }
    }

    // Delete: حذف شخص با Id مشخص
    public void Delete(int id)
    {
        var list = Load();
        var person = list.Persons.FirstOrDefault(p => p.Id == id);
        if (person != null)
        {
            list.Persons.Remove(person);
            Save(list);
        }
    }
}
