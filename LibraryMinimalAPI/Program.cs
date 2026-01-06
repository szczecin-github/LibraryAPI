using LibraryMinimalAPI.Data;
using LibraryMinimalAPI.DTOs;
using LibraryMinimalAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Enable CORS so the local index.html test file can access the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Configure Database (SQLite)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=library.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll"); // Apply CORS policy

// Ensure Database is created on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

// ============================================================================
// AUTHORS ENDPOINTS (/authors)
// ============================================================================
var authors = app.MapGroup("/authors");

// GET /authors
authors.MapGet("/", async (ApplicationDbContext db) =>
    await db.Authors.Select(a => new ShowAuthor(a)).ToListAsync());

// GET /authors/{id}
authors.MapGet("/{id}", async (int id, ApplicationDbContext db) =>
    await db.Authors.FindAsync(id) is Author author
        ? Results.Ok(new ShowAuthor(author))
        : Results.NotFound());

// POST /authors
authors.MapPost("/", async (CreateAuthor input, ApplicationDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.FirstName) || string.IsNullOrWhiteSpace(input.LastName))
        return Results.BadRequest("First name and Last name are required.");

    var author = new Author 
    { 
        FirstName = input.FirstName, 
        LastName = input.LastName 
    };

    db.Authors.Add(author);
    await db.SaveChangesAsync();

    return Results.Created($"/authors/{author.Id}", new ShowAuthor(author));
});

// PUT /authors/{id}
authors.MapPut("/{id}", async (int id, CreateAuthor input, ApplicationDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.FirstName) || string.IsNullOrWhiteSpace(input.LastName))
        return Results.BadRequest("First name and Last name are required.");

    var author = await db.Authors.FindAsync(id);
    if (author is null) return Results.NotFound();

    author.FirstName = input.FirstName;
    author.LastName = input.LastName;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// DELETE /authors/{id}
authors.MapDelete("/{id}", async (int id, ApplicationDbContext db) =>
{
    var author = await db.Authors.FindAsync(id);
    if (author is null) return Results.NotFound();

    db.Authors.Remove(author);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// ============================================================================
// BOOKS ENDPOINTS (/books)
// ============================================================================
var books = app.MapGroup("/books");

// GET /books (Optional filter: ?authorId=1)
books.MapGet("/", async (int? authorId, ApplicationDbContext db) =>
{
    var query = db.Books.Include(b => b.Author).AsQueryable();

    if (authorId.HasValue)
    {
        query = query.Where(b => b.AuthorId == authorId.Value);
    }

    return await query.Select(b => new ShowBook(b)).ToListAsync();
});

// GET /books/{id}
books.MapGet("/{id}", async (int id, ApplicationDbContext db) =>
    await db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id) is Book book
        ? Results.Ok(new ShowBook(book))
        : Results.NotFound());

// POST /books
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
        Author = author // Setting navigation property ensures return DTO is complete
    };

    db.Books.Add(book);
    await db.SaveChangesAsync();

    return Results.Created($"/books/{book.Id}", new ShowBook(book));
});

// PUT /books/{id}
books.MapPut("/{id}", async (int id, CreateBook input, ApplicationDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.Title)) return Results.BadRequest("Title is required.");
    if (input.Year < 0) return Results.BadRequest("Year cannot be negative.");

    var book = await db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
    if (book is null) return Results.NotFound();

    // Verify new author if ID changed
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

// DELETE /books/{id}
books.MapDelete("/{id}", async (int id, ApplicationDbContext db) =>
{
    var book = await db.Books.FindAsync(id);
    if (book is null) return Results.NotFound();

    db.Books.Remove(book);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// ============================================================================
// COPIES ENDPOINTS (/copies)
// ============================================================================
var copies = app.MapGroup("/copies");

// GET /copies
copies.MapGet("/", async (ApplicationDbContext db) =>
    await db.Copies.Select(c => new ShowCopy(c)).ToListAsync());

// GET /copies/{id}
copies.MapGet("/{id}", async (int id, ApplicationDbContext db) =>
    await db.Copies.FindAsync(id) is Copy copy
        ? Results.Ok(new ShowCopy(copy))
        : Results.NotFound());

// POST /copies
copies.MapPost("/", async (CreateCopy input, ApplicationDbContext db) =>
{
    var book = await db.Books.FindAsync(input.BookId);
    if (book is null) return Results.BadRequest("Invalid Book ID.");

    var copy = new Copy 
    { 
        BookId = input.BookId, 
        IsAvailable = input.IsAvailable 
    };

    db.Copies.Add(copy);
    await db.SaveChangesAsync();

    return Results.Created($"/copies/{copy.Id}", new ShowCopy(copy));
});

// PUT /copies/{id}
copies.MapPut("/{id}", async (int id, CreateCopy input, ApplicationDbContext db) =>
{
    var copy = await db.Copies.FindAsync(id);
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

// DELETE /copies/{id}
copies.MapDelete("/{id}", async (int id, ApplicationDbContext db) =>
{
    var copy = await db.Copies.FindAsync(id);
    if (copy is null) return Results.NotFound();

    db.Copies.Remove(copy);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();