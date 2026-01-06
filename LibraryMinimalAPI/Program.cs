using LibraryMinimalAPI.Data;
using LibraryMinimalAPI.DTOs;
using LibraryMinimalAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS for local testing
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=library.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseStaticFiles();

// Ensure DB created and Migrations applied
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

// ============================================================================
// AUTHORS ENDPOINTS
// ============================================================================
var authors = app.MapGroup("/authors");

authors.MapGet("/", async (ApplicationDbContext db) =>
    await db.Authors.Select(a => new ShowAuthor(a)).ToListAsync());

// Zmieniono id na string, aby obsłużyć liczby większe niż long
authors.MapGet("/{id}", async (string id, ApplicationDbContext db) =>
{
    if (!int.TryParse(id, out int idInt)) return Results.NotFound();
    
    return await db.Authors.FindAsync(idInt) is Author author
        ? Results.Ok(new ShowAuthor(author))
        : Results.NotFound();
});

authors.MapPost("/", async (CreateAuthor input, ApplicationDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.FirstName) || string.IsNullOrWhiteSpace(input.LastName))
        return Results.BadRequest("First name and Last name are required.");

    var author = new Author { FirstName = input.FirstName, LastName = input.LastName };
    db.Authors.Add(author);
    await db.SaveChangesAsync();

    return Results.Created($"/authors/{author.Id}", new ShowAuthor(author));
});

authors.MapPut("/{id}", async (string id, CreateAuthor input, ApplicationDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.FirstName) || string.IsNullOrWhiteSpace(input.LastName))
        return Results.BadRequest("First name and Last name are required.");

    if (!int.TryParse(id, out int idInt)) return Results.NotFound();

    var author = await db.Authors.FindAsync(idInt);
    if (author is null) return Results.NotFound();

    author.FirstName = input.FirstName;
    author.LastName = input.LastName;
    await db.SaveChangesAsync();

    return Results.NoContent();
});

authors.MapDelete("/{id}", async (string id, ApplicationDbContext db) =>
{
    if (!int.TryParse(id, out int idInt)) return Results.NotFound();

    var author = await db.Authors.FindAsync(idInt);
    if (author is null) return Results.NotFound();

    db.Authors.Remove(author);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// ============================================================================
// BOOKS ENDPOINTS
// ============================================================================
var books = app.MapGroup("/books");

books.MapGet("/", async (int? authorId, ApplicationDbContext db) =>
{
    var query = db.Books.Include(b => b.Author).AsQueryable();
    if (authorId.HasValue)
        query = query.Where(b => b.AuthorId == authorId.Value);

    return await query.Select(b => new ShowBook(b)).ToListAsync();
});

books.MapGet("/{id}", async (string id, ApplicationDbContext db) =>
{
    if (!int.TryParse(id, out int idInt)) return Results.NotFound();

    return await db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == idInt) is Book book
        ? Results.Ok(new ShowBook(book))
        : Results.NotFound();
});

books.MapPost("/", async (CreateBook input, ApplicationDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.Title)) return Results.BadRequest("Title is required.");
    if (input.Year < 0) return Results.BadRequest("Year cannot be negative.");

    var author = await db.Authors.FindAsync(input.AuthorId);
    if (author is null) return Results.BadRequest("Invalid Author ID.");

    var book = new Book 
    { 
        Title = input.Title, 
        Year = input.Year, 
        AuthorId = input.AuthorId, 
        Author = author 
    };
    db.Books.Add(book);
    await db.SaveChangesAsync();

    return Results.Created($"/books/{book.Id}", new ShowBook(book));
});

books.MapPut("/{id}", async (string id, CreateBook input, ApplicationDbContext db) =>
{
    // Validation first (Test requirement)
    if (string.IsNullOrWhiteSpace(input.Title)) return Results.BadRequest("Title is required.");
    if (input.Year < 0) return Results.BadRequest("Year cannot be negative.");

    // Check ID valid
    if (!int.TryParse(id, out int idInt)) return Results.NotFound();

    var book = await db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == idInt);
    if (book is null) return Results.NotFound();

    if (book.AuthorId != input.AuthorId)
    {
        var newAuthor = await db.Authors.FindAsync(input.AuthorId);
        if (newAuthor is null) return Results.BadRequest("Invalid Author ID.");
        book.Author = newAuthor;
        book.AuthorId = input.AuthorId;
    }

    book.Title = input.Title;
    book.Year = input.Year;
    await db.SaveChangesAsync();

    return Results.NoContent();
});

books.MapDelete("/{id}", async (string id, ApplicationDbContext db) =>
{
    if (!int.TryParse(id, out int idInt)) return Results.NotFound();

    var book = await db.Books.FindAsync(idInt);
    if (book is null) return Results.NotFound();

    db.Books.Remove(book);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// ============================================================================
// COPIES ENDPOINTS
// ============================================================================
var copies = app.MapGroup("/copies");

copies.MapGet("/", async (ApplicationDbContext db) =>
    await db.Copies.Select(c => new ShowCopy(c)).ToListAsync());

copies.MapGet("/{id}", async (string id, ApplicationDbContext db) =>
{
    if (!int.TryParse(id, out int idInt)) return Results.NotFound();
    
    return await db.Copies.FindAsync(idInt) is Copy copy
        ? Results.Ok(new ShowCopy(copy))
        : Results.NotFound();
});

copies.MapPost("/", async (CreateCopy input, ApplicationDbContext db) =>
{
    var book = await db.Books.FindAsync(input.BookId);
    if (book is null) return Results.BadRequest("Invalid Book ID.");

    var copy = new Copy { BookId = input.BookId, IsAvailable = input.IsAvailable };
    db.Copies.Add(copy);
    await db.SaveChangesAsync();

    return Results.Created($"/copies/{copy.Id}", new ShowCopy(copy));
});

copies.MapPut("/{id}", async (string id, CreateCopy input, ApplicationDbContext db) =>
{
    if (!int.TryParse(id, out int idInt)) return Results.NotFound();

    var copy = await db.Copies.FindAsync(idInt);
    if (copy is null) return Results.NotFound();

    if (copy.BookId != input.BookId)
    {
        var book = await db.Books.FindAsync(input.BookId);
        if (book is null) return Results.BadRequest("Invalid Book ID.");
        copy.BookId = input.BookId;
    }

    copy.IsAvailable = input.IsAvailable;
    await db.SaveChangesAsync();

    return Results.NoContent();
});

copies.MapDelete("/{id}", async (string id, ApplicationDbContext db) =>
{
    if (!int.TryParse(id, out int idInt)) return Results.NotFound();

    var copy = await db.Copies.FindAsync(idInt);
    if (copy is null) return Results.NotFound();

    db.Copies.Remove(copy);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();