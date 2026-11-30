using System.Text.Json;
using BookClub.DataAccess;
using BookClub.DataAccess.Persistence;

string filePath = Path.Combine(
    AppContext.BaseDirectory,
    "Data",
    "example.json");

JsonDataLoader loader = new();
DataContext dataContext;


try
{
    dataContext = loader.Load(filePath);
}
catch (JsonException ex)
{
    DisplayError($"Invalid JSON structure: {ex.Message}");
    return;
}
catch (IOException ex)
{
    DisplayError($"File reading error: {ex.Message}");
    return;
}
catch (UnauthorizedAccessException ex)
{
    DisplayError($"Access denied: {ex.Message}");
    return;
}
catch (ArgumentException ex)
{
    DisplayError($"Invalid input data: {ex.Message}");
    return;
}
catch (InvalidOperationException ex)
{
    DisplayError($"Data integrity error: {ex.Message}");
    return;
}

Console.WriteLine("Data loaded successfully.");

Console.WriteLine();

Console.WriteLine($"Categories:    {dataContext.Categories.GetAll().Count}");
Console.WriteLine($"Members:       {dataContext.Members.GetAll().Count}");
Console.WriteLine($"Books:         {dataContext.Books.GetAll().Count}");
Console.WriteLine($"Clubs:         {dataContext.Clubs.GetAll().Count}");
Console.WriteLine($"Events:        {dataContext.Events.GetAll().Count}");
Console.WriteLine($"Registrations: {dataContext.Registrations.GetAll().Count}");
Console.WriteLine($"Reviews:       {dataContext.Reviews.GetAll().Count}");

var category = dataContext.Categories.GetById("CAT01")!;
var book = dataContext.Books.GetById("B501")!;
var club = dataContext.Clubs.GetById("C101")!;
var eventEntity = dataContext.Events.GetById("E1001")!;
var member = dataContext.Members.GetById("M002")!;
var registration = dataContext.Registrations.GetById("REG01")!;
var review = dataContext.Reviews.GetById("REV01")!;

Console.WriteLine();
Console.WriteLine("Reference integrity:");

Console.WriteLine($"Book -> Category: {ReferenceEquals(book.Category, category)}");
Console.WriteLine($"Club -> Category: {ReferenceEquals(club.Category, category)}");
Console.WriteLine($"Event -> Book: {ReferenceEquals(eventEntity.Book, book)}");
Console.WriteLine($"Event -> Club: {ReferenceEquals(eventEntity.Club, club)}");
Console.WriteLine($"Registration -> Event: {ReferenceEquals(registration.Event, eventEntity)}");
Console.WriteLine($"Registration -> Member: {ReferenceEquals(registration.Member, member)}");
Console.WriteLine($"Review -> Book: {ReferenceEquals(review.Book, book)}");
Console.WriteLine($"Review -> Member: {ReferenceEquals(review.Member, member)}");
Console.WriteLine($"Club membership: {club.IsMember(member)}");

Console.ReadLine();


static void DisplayError(string message)
{
    ConsoleColor previousColor = Console.ForegroundColor;

    Console.ForegroundColor = ConsoleColor.Red;
    Console.Error.WriteLine($"[ERROR] {message}");
    Console.ForegroundColor = previousColor;
}