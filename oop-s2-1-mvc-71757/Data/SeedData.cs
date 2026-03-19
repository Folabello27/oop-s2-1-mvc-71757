using Bogus;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using oop_s2_1_mvc_71757.Models;

namespace oop_s2_1_mvc_71757.Data;

public static class SeedData
{
    public static async Task EnsureSeededAsync(IServiceProvider services, IConfiguration configuration)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        const string adminRole = "Admin";

        if (!await roleManager.RoleExistsAsync(adminRole))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(adminRole));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to create Admin role.");
            }
        }

        var adminEmail = configuration["AdminUser:Email"] ?? "admin@library.local";
        var adminPassword = configuration["AdminUser:Password"] ?? "Admin123$";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var userResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!userResult.Succeeded)
            {
                var errors = string.Join("; ", userResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to create Admin user: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, adminRole))
        {
            var addRoleResult = await userManager.AddToRoleAsync(adminUser, adminRole);
            if (!addRoleResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to add Admin user to Admin role.");
            }
        }

        if (await db.Books.AnyAsync() || await db.Members.AnyAsync() || await db.Loans.AnyAsync())
        {
            return;
        }

        var categories = new[] { "Fiction", "Non-Fiction", "Science", "History", "Fantasy", "Mystery", "Biography" };
        var bookSeeds = new List<(string Title, string Author, string Category)>
        {
            ("The River Between Us", "Anna Greene", "Fiction"),
            ("Practical C#", "Michael Carter", "Science"),
            ("World History Atlas", "Sophia Patel", "History"),
            ("The Silent Library", "James Holloway", "Mystery"),
            ("Stars and Beyond", "Elena Ruiz", "Science"),
            ("Gardens of the Past", "Noah Bennett", "History"),
            ("The Last Lighthouse", "Chloe Harris", "Fiction"),
            ("Mindful Living", "Aisha Morgan", "Non-Fiction"),
            ("Algorithms Explained", "Victor Nguyen", "Science"),
            ("Hidden Trails", "Grace O'Connor", "Mystery"),
            ("The Glass Kingdom", "Liam Brooks", "Fantasy"),
            ("Beyond the Map", "Isabella Ward", "Biography"),
            ("Ocean of Time", "Daniel Price", "Fiction"),
            ("Healthy Habits", "Priya Shah", "Non-Fiction"),
            ("The Night Archivist", "Ethan Clarke", "Mystery"),
            ("Foundations of Design", "Maya Lopez", "Non-Fiction"),
            ("Legends of Aria", "Lucas Reed", "Fantasy"),
            ("The Codebreaker", "Harper Wells", "Biography"),
            ("The Art of Learning", "Evelyn Park", "Non-Fiction"),
            ("Echoes of Winter", "Owen Hughes", "Fiction")
        };

        var memberSeeds = new List<(string FullName, string Email, string Phone)>
        {
            ("Ava Johnson", "ava.johnson@example.com", "555-0101"),
            ("Liam Smith", "liam.smith@example.com", "555-0102"),
            ("Olivia Brown", "olivia.brown@example.com", "555-0103"),
            ("Noah Davis", "noah.davis@example.com", "555-0104"),
            ("Emma Wilson", "emma.wilson@example.com", "555-0105"),
            ("Lucas Martinez", "lucas.martinez@example.com", "555-0106"),
            ("Mia Anderson", "mia.anderson@example.com", "555-0107"),
            ("Ethan Thomas", "ethan.thomas@example.com", "555-0108"),
            ("Sophia Lee", "sophia.lee@example.com", "555-0109"),
            ("James Walker", "james.walker@example.com", "555-0110")
        };

        var isbnFaker = new Faker();
        var books = bookSeeds
            .Select(seed => new Book
            {
                Title = seed.Title,
                Author = seed.Author,
                Category = seed.Category,
                Isbn = isbnFaker.Random.Replace("###-##########"),
                IsAvailable = true
            })
            .ToList();

        var members = memberSeeds
            .Select(seed => new Member
            {
                FullName = seed.FullName,
                Email = seed.Email,
                Phone = seed.Phone
            })
            .ToList();

        db.Books.AddRange(books);
        db.Members.AddRange(members);
        await db.SaveChangesAsync();

        var loans = new List<Loan>();
        var random = new Random(1234);
        var activeBookIds = new HashSet<int>();
        var today = DateTime.Today;

        for (var i = 0; i < 15; i++)
        {
            var member = members[random.Next(members.Count)];
            Book book;
            if (i >= 7)
            {
                var availableBooks = books.Where(b => !activeBookIds.Contains(b.Id)).ToList();
                if (availableBooks.Count == 0)
                {
                    availableBooks = books;
                }

                book = availableBooks[random.Next(availableBooks.Count)];
            }
            else
            {
                book = books[random.Next(books.Count)];
            }

            var loanDate = today.AddDays(-random.Next(1, 30));
            var dueDate = loanDate.AddDays(14);

            DateTime? returnedDate = null;
            if (i < 7)
            {
                returnedDate = loanDate.AddDays(random.Next(1, 10));
            }
            else if (i < 11)
            {
                returnedDate = null;
            }
            else
            {
                returnedDate = null;
                dueDate = today.AddDays(-random.Next(1, 10));
            }

            loans.Add(new Loan
            {
                BookId = book.Id,
                MemberId = member.Id,
                LoanDate = loanDate,
                DueDate = dueDate,
                ReturnedDate = returnedDate
            });

            if (returnedDate == null)
            {
                book.IsAvailable = false;
                activeBookIds.Add(book.Id);
            }
        }

        db.Loans.AddRange(loans);
        await db.SaveChangesAsync();
    }
}
