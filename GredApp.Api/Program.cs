using GredApp.Api;
using GredApp.Api.Extensions;
using GredProject.Services;
using GredProject.Services.IServices;
using GredProject.Services.Services;
using LungCare.Business.Services;
using LungCare.Data;

var builder = WebApplication.CreateBuilder(args);

#region Add services to the container

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGenJWTAuth();
builder.Services.AddDataAccessRegister(builder.Configuration);
builder.Services.AddScoped<IDataSeeding, DataSeeding>();
builder.Services.AddServices();
builder.Services.AddJWTService(builder.Configuration);
builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddDataServices();
builder.Services.AddHostedService<DeleteUnconfirmedUsersService>();
#endregion

var app = builder.Build();


#region  Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
await app.SeedDataAsync();
app.UseHttpsRedirection();


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
#endregion

app.Run();
