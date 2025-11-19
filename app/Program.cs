using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
//using app.Models;
List<User> meta = new List<User>
{
    new User("Tom", 37),
    new User("Bob", 41),
    new User("Sam", 24)
};
//
var builder = WebApplication.CreateBuilder(args);//
var app = builder.Build(); //app middlewire
//

app.Use(async (context, next) =>
{
    //1 действие
    Console.WriteLine($"Терминальный midllewire => {DateTime.Now.ToShortDateString()}");
    await next(context); // Передаём управление следующему(!не ветвелние)
    //действие после терминального
});



app.Run(async (context) =>
{
    //Терминальный
    var response = context.Response;
    response.Headers.ContentLanguage = "ru-RU";//head
    response.Headers.ContentType = "application/json; charset=utf-8";
    response.Headers.Append("secret-id", "255");
    context.Response.StatusCode = 200;

    await context.Response.WriteAsJsonAsync(meta); //body   
    //await context.Response.WriteAsJsonAsync(new { message = "Json данные" });

});


//маршрутизация
app.Map("/a", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        //var user = await context.Request.ReadFromJsonAsync<User>();/чтение класса как json обьекта
        await context.Response.WriteAsJsonAsync(new { message = "Json данные" });
        });
        
});

app.Map("/s", appBuilder => //лучше использовать App.MapGet, т.к принимает только GET запросы
{
    appBuilder.Run(async context =>
    {
        context.Response.Headers.ContentLanguage = "ru-RU";
        context.Response.Headers.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync("Обычный текст");
        });
});

app.Map("/Index", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.SendFileAsync("HTML/index.html");

    });
});

app.Map("/HJson" , appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.SendFileAsync("HTML/Json.html");
    });
});

app.Map("/IndexJson", appBuilder => 
{
    appBuilder.Run(async context => 
    {
        
            var message = "no data";
            try
            {
                var User = await context.Request.ReadFromJsonAsync<User>();//Полноценная десереализация json-а
                if (User != null)
                {
                    message = $"Name:{User.name} and Age:{User.age}";
                }
                await context.Response.WriteAsJsonAsync(new {text = message });
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync($"Ошибка: {ex.Message}");
                return;
            }
    });
});

app.Map("/List", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        try
        {
            var nouser = await context.Request.ReadFromJsonAsync<User>();
            if (nouser != null)
            {
                meta.Add(new User(nouser.name, nouser.age));
                await context.Response.WriteAsJsonAsync(meta);
            }
            else
            {
                context.Response.StatusCode = 400; // Bad Request
                await context.Response.WriteAsJsonAsync(new { error = "Некорректные данные" });
            }
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500; // Internal Server Error
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
    });
});

app.Map("/form", appBuilder =>
{
    appBuilder.Run(async context => 
    {
        var form = await context.Request.ReadFormAsync();
        string name = form["name"];
        string age = form["age"];
        string clas = form["clas"];

        var result = new
        {
            Name = name,
            Age = age,
            Class = clas
        };


        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(result);
        //await context.Response.WriteAsJsonAsync(UserData); //можно использовать полноценный класс
    });
});



app.UseStaticFiles();
app.Run();


public class UserData
{
    public string Name { get; set; }
    public string Age { get; set; }
    public string Class { get; set; }
}

public record User(string name, int age);



