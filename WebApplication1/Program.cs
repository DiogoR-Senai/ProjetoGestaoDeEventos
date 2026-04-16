using FireSharp.Config;
using FireSharp.Interfaces;
using WebApplication1.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuração do Firebase
IFirebaseConfig config = new FirebaseConfig
{
    AuthSecret = "Ked0PCwriCd0yt6FcEe5paD5rF3CpeFGnc4nd3Oh",
    BasePath = "https://projetoevento-f0b7c-default-rtdb.firebaseio.com/"
};

IFirebaseClient client = new FireSharp.FirebaseClient(config);
builder.Services.AddSingleton<IFirebaseClient>(client);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();