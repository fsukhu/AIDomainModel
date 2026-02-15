using AIDomainModel.Domain;

namespace AIDomainModel.Ui.Services;

public sealed class PersonStore
{
    private readonly List<PersonRecord> _people = new();

    public IReadOnlyList<PersonRecord> GetAll()
    {
        return _people;
    }

    public PersonRecord? GetById(Guid id)
    {
        return _people.Find(person => person.Id == id);
    }

    public PersonRecord Add(Person person)
    {
        var record = new PersonRecord(Guid.NewGuid(), Clone(person));
        _people.Add(record);
        return record;
    }

    public bool Update(Guid id, Person person)
    {
        var index = _people.FindIndex(record => record.Id == id);
        if (index < 0)
        {
            return false;
        }

        _people[index] = new PersonRecord(id, Clone(person));
        return true;
    }

    public bool Delete(Guid id)
    {
        var index = _people.FindIndex(record => record.Id == id);
        if (index < 0)
        {
            return false;
        }

        _people.RemoveAt(index);
        return true;
    }

    private static Person Clone(Person source)
    {
        return new Person
        {
            FirstName = source.FirstName,
            LastName = source.LastName,
            Description = source.Description,
            Photo = source.Photo
        };
    }
}

public sealed record PersonRecord(Guid Id, Person Person);
