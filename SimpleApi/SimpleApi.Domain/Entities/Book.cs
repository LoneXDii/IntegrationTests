using SimpleApi.Domain.Entities.Abstractions;

namespace SimpleApi.Domain.Entities;

public class Book : IEntity
{
    public int Id { get; set; }
    public string Isbn { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}
