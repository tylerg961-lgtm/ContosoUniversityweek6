using ContosoUniversity.Data;
using Microsoft.EntityFrameworkCore;


public class Program
{

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorPages();

        builder.Services.AddDbContext<SchoolContext>(options =>
          options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolContext")));

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        // Add health checks
        builder.Services.AddHealthChecks();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }
        else
        {
            app.UseDeveloperExceptionPage();
            app.UseMigrationsEndPoint();
        }

        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            var context = services.GetRequiredService<SchoolContext>();

            DbInitializer.Initialize(context);
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        // Map /healthz endpoint
        app.MapHealthChecks("/healthz");

        app.MapRazorPages();

        app.Run();

    }
}