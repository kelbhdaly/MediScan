using GredProject.DataAccess;
using GredProject.Services.IServices;

namespace GredApp.Api.Extensions
{
    public static class ApplicationRegistration
    {
       public static async Task SeedDataAsync(this WebApplication app)
        {
            var scope = app.Services.CreateScope();
            var objectOfDataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await objectOfDataSeeding.SeedAsync();
           
        }
    }
}
