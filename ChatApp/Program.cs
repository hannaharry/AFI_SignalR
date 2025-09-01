using ChatApp.DataService;
using ChatApp.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRazorPages(); 

builder.Services.AddSignalR();

builder.Services.AddSingleton<SharedDb>();

builder.Services.AddCors(options =>
{
	options.AddPolicy("reactapp", builder =>
	{
		builder.WithOrigins("http://localhost:3000")
		   .AllowAnyHeader()
		   .AllowAnyMethod()
		   .AllowCredentials();
	});
});



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("reactapp");
app.UseAuthorization();
app.MapControllers();
app.MapHub<ChatHub>("/chat");

app.Run();