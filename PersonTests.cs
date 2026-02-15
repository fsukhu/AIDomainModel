using AIDomainModel.Domain;
using Xunit;

namespace AIDomainModel.Tests;

public class PersonTests
{
    [Fact]
    public void CanCreatePerson()
    {
        var person = new Person();

        Assert.NotNull(person);
    }

    [Fact]
    public void CanSetAndGetFirstName()
    {
        var person = new Person();

        person.FirstName = "Ada";

        Assert.Equal("Ada", person.FirstName);
    }

    [Fact]
    public void CanSetAndGetLastName()
    {
        var person = new Person();

        person.LastName = "Lovelace";

        Assert.Equal("Lovelace", person.LastName);
    }

    [Fact]
    public void CanSetAndGetDescription()
    {
        var person = new Person();

        person.Description = "Mathematician and writer.";

        Assert.Equal("Mathematician and writer.", person.Description);
    }

    [Fact]
    public void CanSetAndGetPhoto()
    {
        var person = new Person();

        person.Photo = "https://example.com/ada.png";

        Assert.Equal("https://example.com/ada.png", person.Photo);
    }
}
