using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;

using Bison.Razor.Areas.Identity;
using Bison.Infrastructure.Database;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Services;
using DafnyAdapters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register an in-memory cache for session storage.
builder.Services.AddDistributedMemoryCache();

// Register session services before building the application.
builder.Services.AddSession();

// Use BISONDBPATH if provided, otherwise store the EF Core SQLite database in the system temp directory.
var dbPath = Environment.GetEnvironmentVariable("BISONDBPATH");

if (string.IsNullOrEmpty(dbPath)) {
    var home = Environment.GetEnvironmentVariable("HOME");

    // Azure App Service sets HOME to something like C:\home
    if (!string.IsNullOrEmpty(home) &&
        (home.Contains("home", StringComparison.OrdinalIgnoreCase))) {
        dbPath = Path.Combine(home, "data", "bison-ef.db");
        Console.WriteLine("___________________________________________________________");
        Console.WriteLine($"BISONDBPATH not set, using home path: {dbPath}");
    } else {
        dbPath = Path.Combine(Path.GetTempPath(), "bison-ef.db");
        Console.WriteLine("___________________________________________________________");
        Console.WriteLine($"BISONDBPATH not set, using temp path: {dbPath}");
    }
} else {
    Console.WriteLine("___________________________________________________________");
    Console.WriteLine($"BISONDBPATH set, using path: {dbPath}");
}

var uploadPath = Path.GetFullPath(dbPath!) + ".uploads";
Directory.CreateDirectory(uploadPath);
builder.Configuration["ObservationUploadPath"] = uploadPath;

builder.Services.AddDbContext<BisonDBContext>(options => options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
})
.AddEntityFrameworkStores<BisonDBContext>()
.AddSignInManager<BisonSignInManager>();

builder.Services.AddScoped<IObservationService, ObservationService>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<ITaxonFilterService, TaxonFilterService>();

var githubClientId = builder.Configuration["authentication:github:clientId"];
var githubClientSecret = builder.Configuration["authentication:github:clientSecret"];

if (!string.IsNullOrEmpty(githubClientId) && !string.IsNullOrEmpty(githubClientSecret)) {
    builder.Services.AddAuthentication()
        .AddGitHub(o =>
        {
            o.ClientId = githubClientId;
            o.ClientSecret = githubClientSecret;
            o.CallbackPath = "/signin-github";
        });
}

var app = builder.Build();

// Ensure the database exists, then seed it with the example data from DbInitializer.
using (var scope = app.Services.CreateScope()) {
    var context = scope.ServiceProvider.GetRequiredService<BisonDBContext>();

    context.Database.EnsureCreated();

    // Open a connection to check whether the Posts table already contains the new optional PictureUrl column.
    var connection = context.Database.GetDbConnection();
    connection.Open();

    try {
        // Retrieve information about the existing columns.
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA table_info('Posts');";

        using var reader = command.ExecuteReader();

        bool pictureColumnExists = false;

        // Check if PictureUrl already exists in the database.
        while (reader.Read()) {
            if (reader.GetString(1) == "PictureUrl") {
                pictureColumnExists = true;
                break;
            }
        }

        reader.Close();

        // Add PictureUrl only if it does not already exist.
        // NULL allows older observations to remain without pictures.
        if (!pictureColumnExists) {
            context.Database.ExecuteSqlRaw("ALTER TABLE Posts ADD COLUMN PictureUrl TEXT NULL;");
        }

        //check whether the License column exists.
        bool licenseColumnExists = false;

        using (var licenseCommand = connection.CreateCommand()) {
            licenseCommand.CommandText = "PRAGMA table_info('Posts');";

            using var licenseReader = licenseCommand.ExecuteReader();

            while (licenseReader.Read()) {
                if (licenseReader.GetString(1) == "License") {
                    licenseColumnExists = true;
                    break;
                }
            }
        }

        //add the License column if it does not exist.
        if (!licenseColumnExists) {
            context.Database.ExecuteSqlRaw(
                "ALTER TABLE Posts ADD COLUMN License TEXT NULL;"
            );
        }

        //check whether the IsDeleted column exists.
        bool isDeletedColumnExists = false;

        using (var deletedCommand = connection.CreateCommand()) {
            deletedCommand.CommandText = "PRAGMA table_info('AspNetUsers');";

            using var deletedReader = deletedCommand.ExecuteReader();

            while (deletedReader.Read()) {
                if (deletedReader.GetString(1) == "IsDeleted") {
                    isDeletedColumnExists = true;
                    break;
                }
            }
        }

        //add the IsDeleted column if it does not exist.
        if (!isDeletedColumnExists) {
            context.Database.ExecuteSqlRaw(
                "ALTER TABLE AspNetUsers ADD COLUMN IsDeleted INTEGER NOT NULL DEFAULT 0;"
            );
        }

    } finally {
        // Always close the connection, even if an error occurs.
        connection.Close();
    }

    DbInitializer.SeedDatabase(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions {
        FileProvider = new PhysicalFileProvider(uploadPath),
        RequestPath = "/observation-images",
        OnPrepareResponse = context => { 
            context.Context.Response.Headers["X-Content-Type-Options"] = "nosniff"; 
        }
    }
);

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

//app.UseSession();

app.MapRazorPages();

app.Run();

//Needed for Razor pages integration tests to locate the program
public partial class Program {
}