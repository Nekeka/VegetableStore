using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using VegetableStore.Data;
using VegetableStore.Models;
using VegetableStore.Rendering;
using VegetableStore.Validation;

namespace VegetableStore;

public class  Program
{
    // 2.1

    public static void Main(string[] args)
    {
        
        
        
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddAntiforgery();
        // 2.2
        builder.Services.AddSingleton<PageRenderer>(); // singleton 1 об'єкт на всю програму 
        builder.Services.AddSingleton<IVegetableRepository, InMemoryVegetableRepository>(); // зареєстрували DI
        
        // 2.4

        var app = builder.Build();

        // працюємо
        app.UseStaticFiles();
        app.UseAntiforgery();

        

        app.MapGet("/", Index);                                                        
        app.MapPost("/vegetables", AddVegetable);                
        app.MapGet("/vegetables/{id:int}/edit", EditForm);                             // update форма
        app.MapPost("/vegetables/{id:int}/edit", UpdateVegetable); //update збереження
        app.MapPost("/vegetables/{id:int}/delete", DeleteVegetable);                   //delete

        app.Run();
    }

    private static string AntiForgeryToken(IAntiforgery antiforgery, HttpContext httpContext)
    {
        var tokens = antiforgery.GetAndStoreTokens(httpContext);
        return $"""<input type = "hidden" name = "{tokens.FormFieldName}" value = "{tokens.RequestToken}">""";
    }
        
    private static IResult Index(PageRenderer pages, IVegetableRepository Repository, IAntiforgery antiforgery, HttpContext httpContext)
    {
        return pages.Index(Repository.GetAll(), antiforgeryField: AntiForgeryToken(antiforgery, httpContext));
    }


    private static IResult AddVegetable(
        [FromForm] string name,
        [FromForm] string type,
        [FromForm] decimal price,
        IVegetableRepository Repository,
        PageRenderer pages,
        IAntiforgery antiforgery,
        HttpContext context)
    {
        //2.3
        var errors = VegetableValidator.Validate(name, type, price);
        if (errors.Count > 0)
        {
            return pages.Index(
                Repository.GetAll(),
                errors: errors,
                name: name,
                type: type,
                price: price,
                antiforgeryField:AntiForgeryToken(antiforgery, context),
                statusCode: StatusCodes.Status400BadRequest);
        }
        Repository.Add(name.Trim(), type.Trim(), price);
        return Results.Redirect("/");
    }


    private static IResult EditForm(
        int id,
        IVegetableRepository repository,
        PageRenderer pages,
        IAntiforgery antiforgery,
        HttpContext context)
    {
        var vegetable = repository.GetById(id);
        if (vegetable is null)
            return pages.NotFound($"Овоч з id={id} не знайдено");

        return pages.Edit(vegetable, antiforgeryField: AntiForgeryToken(antiforgery, context));
    }


    private static IResult UpdateVegetable(
        int id,
        [FromForm] string name,
        [FromForm] string type,
        [FromForm] decimal price,
        PageRenderer pages,
        HttpContext context,
        IAntiforgery antiforgery,
        IVegetableRepository Repository)
    {
        // 2.3
        if (Repository.GetById(id) is null)
            return pages.NotFound($"Овоч з id={id} не знайдено");

        var errors = VegetableValidator.Validate(name, type, price);
        if (errors.Count > 0)
        {
            var entered = new VegetableModel(id, name, type, price);
            return pages.Edit(
                entered,
                errors: errors,
                statusCode: StatusCodes.Status400BadRequest,antiforgeryField:AntiForgeryToken(antiforgery, context));
        }

        if (!Repository.Update(id, name.Trim(), type.Trim(), price))
            return pages.NotFound($"Овоч з id={id} не знайдено");

        return Results.Redirect("/");
    }


    // private static IResult DeleteVegetable(int id, PageRenderer pages,IVegetableRepository Repository)
    // {
    //     if (!Repository.Delete(id))
    //         return pages.NotFound($"Овоч з id={id} не знайдено");
    //
    //     return Results.Redirect("/");
    // }
    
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

        if (!repository.Delete(id))
            return pages.NotFound($"Овоч з id={id} не знайдено");

        return Results.Redirect("/");
    }
}
