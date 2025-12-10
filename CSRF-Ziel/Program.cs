namespace Web_TagHelper
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Nur Razor Pages verwenden
            builder.Services.AddRazorPages();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Falls Auth benötigt wird, hier aktivieren
            // app.UseAuthentication();
            app.UseAuthorization();

            // Razor Pages als einzige Endpoints
            app.MapRazorPages();

            app.Run();
        }
    }
}