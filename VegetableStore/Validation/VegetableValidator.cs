namespace VegetableStore.Validation;
//1
public static class VegetableValidator
{
    public const int MaxNameLength = 50;
    public const int MaxTypeLength = 30;
    public const decimal MaxPrice = 100_000m;

    public static List<string> Validate(string name, string type, decimal price)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
            errors.Add("Назва не може бути порожньою.");
        else if (name.Trim().Length > MaxNameLength)
            errors.Add($"Назва не може бути довшою за {MaxNameLength} символів.");

        if (string.IsNullOrWhiteSpace(type))
            errors.Add("Тип не може бути порожнім.");
        else if (type.Trim().Length > MaxTypeLength)
            errors.Add($"Тип не може бути довшим за {MaxTypeLength} символів.");

        if (price < 0)
            errors.Add("Ціна не може бути від'ємною.");
        else if (price > MaxPrice)
            errors.Add($"Ціна не може перевищувати {MaxPrice} грн.");

        return errors;
    }
}
