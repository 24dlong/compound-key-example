namespace BooksService.Types;

[QueryType]
public static class Query
{
    public static Book GetBook()
        => new Book
        {
            Title = "C# in depth.",
            PersonId = 1,
            PublisherContactEmployeeId = 1,
            PublisherId = 10
        };
}
