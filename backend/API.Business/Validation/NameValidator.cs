namespace API.Business.Validation;

public static class NameValidator
{
    public static Dictionary<string, string[]> Validate(string? name)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(name))
        {
            errors["Nome"] = ["O campo Nome é obrigatório."];
        }
        else if (name.Trim().Length < 5)
        {
            errors["Nome"] = ["O campo Nome deve possuir no mínimo 5 caracteres."];
        }

        return errors;
    }
}
