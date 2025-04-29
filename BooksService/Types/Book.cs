namespace BooksService.Types;

public class Book
{
    public required string Title { get; set; }
    
    public int PersonId { get; set; }
    
    public int PublisherId { get; set; }
    
    public int PublisherContactEmployeeId { get; set; }
}

[ObjectType<Book>]
public static partial class ConsumerType
{
    static partial void Configure(IObjectTypeDescriptor<Book> descriptor)
    {
        descriptor.Ignore(x => x.PublisherId);
        descriptor.Ignore(x => x.PublisherContactEmployeeId);
    }

    public static Person GetAuthor([Parent] Book book)
    {
        return new Person(book.PersonId);
    }
    
    public static Employee GetPublisherContact([Parent] Book book)
    {
        return new Employee(book.PublisherId, book.PublisherContactEmployeeId);
    }
}

public sealed record Person(int PersonId);
public sealed record Employee(int EmployerId, int EmployeeId);