using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using VegetableStore.Data;
using VegetableStore.Models;
using VegetableStore.Rendering;
using VegetableStore.Validation;


namespace VegetableStore;

public class Program
{
    // 2.1

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddAntiforgery();
        // 2.2
        builder.Services.AddSingleton<PageRenderer>(); // singleton 1 об'єкт на всю програму
        builder.Services.AddScoped<IVegetableRepository, EfVegetableRepository>(); // зареєстрували DI
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

        // 2.4

        var app = builder.Build();

        // працюємо
        app.UseStaticFiles();
        app.UseAntiforgery();

        app.MapGet("/", Index);
        app.MapPost("/vegetables", AddVegetable);
        app.MapGet("/vegetables/{id:int}/edit", EditForm);                             // update форма
        app.MapPost("/vegetables/{id:int}/edit", UpdateVegetable);                     // update збереження
        app.MapPost("/vegetables/{id:int}/delete", DeleteVegetable);                   // delete

        app.Run();


        // Task - (void) Обіцянка, що робота колись завершиться
        // Task<T> -- робота завершиться, але точно буде результат <T>
        // await -- відпускаю потік, поки обіцянка не виконується, і дай мені результат <T>
        // async ПОЗНАЧКА на методі, що всередині є await, без цього await не можна писати
    }

    private static string AntiForgeryToken(IAntiforgery antiforgery, HttpContext httpContext)
    {
        var tokens = antiforgery.GetAndStoreTokens(httpContext);
        return $"""<input type="hidden" name="{tokens.FormFieldName}" value="{tokens.RequestToken}">""";
    }

    private static async Task<IResult> Index(
        PageRenderer pages,
        IVegetableRepository repository,
        IAntiforgery antiforgery,
        HttpContext context)
    {
        var vegetables = await repository.GetAllAsync();
        return pages.Index(vegetables, antiforgeryField: AntiForgeryToken(antiforgery, context));
    }


    private static async Task<IResult> AddVegetable(
        [FromForm] string name,
        [FromForm] string type,
        [FromForm] decimal price,
        IVegetableRepository repository,
        PageRenderer pages,
        IAntiforgery antiforgery,
        HttpContext context)
    {
        //2.3
        var errors = VegetableValidator.Validate(name, type, price);
        if (errors.Count > 0)
        {
            return pages.Index(
                await repository.GetAllAsync(),
                errors: errors,
                name: name,
                type: type,
                price: price,
                antiforgeryField: AntiForgeryToken(antiforgery, context),
                statusCode: StatusCodes.Status400BadRequest);
        }

        await repository.AddAsync(name.Trim(), type.Trim(), price);
        return Results.Redirect("/");
    }


    private static async Task<IResult> EditForm(
        int id,
        IVegetableRepository repository,
        PageRenderer pages,
        IAntiforgery antiforgery,
        HttpContext context)
    {
        var vegetable = await repository.GetByIdAsync(id);
        if (vegetable is null)
            return pages.NotFound($"Овоч з id={id} не знайдено");

        return pages.Edit(vegetable, antiforgeryField: AntiForgeryToken(antiforgery, context));
    }


    private static async Task<IResult> UpdateVegetable(
        int id,
        [FromForm] string name,
        [FromForm] string type,
        [FromForm] decimal price,
        PageRenderer pages,
        HttpContext context,
        IAntiforgery antiforgery,
        IVegetableRepository repository)
    {
        // 2.3
        // await обов'язковий: без нього порівнюємо з null сам Task, а він ніколи не null
        if (await repository.GetByIdAsync(id) is null)
            return pages.NotFound($"Овоч з id={id} не знайдено");

        var errors = VegetableValidator.Validate(name, type, price);
        if (errors.Count > 0)
        {
            var entered = new VegetableModel(id, name, type, price);
            return pages.Edit(
                entered,
                errors: errors,
                statusCode: StatusCodes.Status400BadRequest,
                antiforgeryField: AntiForgeryToken(antiforgery, context));
        }

        if (!await repository.UpdateAsync(id, name.Trim(), type.Trim(), price))
            return pages.NotFound($"Овоч з id={id} не знайдено");

        return Results.Redirect("/");
    }


    private static async Task<IResult> DeleteVegetable(
        int id,
        IVegetableRepository repository,
        PageRenderer pages,
        IAntiforgery antiforgery,
        HttpContext context)
    {
        // У Delete немає [FromForm]-параметрів, тому ASP.NET автоматично
        // токен НЕ перевіряє. Робимо це самі:
        if (!await antiforgery.IsRequestValidAsync(context))
            return Results.BadRequest("Недійсний antiforgery-токен");

        if (!await repository.DeleteAsync(id))
            return pages.NotFound($"Овоч з id={id} не знайдено");

        return Results.Redirect("/");
    }
}
