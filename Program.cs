using EventosWeb.Pages;

namespace EventosWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapRazorPages();

            // Configurar o delegate para registrar eventos no console
            AddEventModel.EventCreated += evento =>
            {
                Console.WriteLine($"📅 NOVO EVENTO CRIADO:");
                Console.WriteLine($"   Título: {evento.Titulo}");
                Console.WriteLine($"   Data: {evento.Data:dd/MM/yyyy HH:mm}");
                Console.WriteLine($"   Local: {evento.Local}");
                Console.WriteLine($"   Registrado em: {DateTime.Now:HH:mm:ss}");
                Console.WriteLine();
            };

            app.Run();
        }
    }
}
