using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models;

public class IsbnAttribute : ValidationAttribute
{
    public bool RequireChecksum { get; set; } = false;

    public IsbnAttribute() => ErrorMessage = "Niepoprawny format ISBN (wymagane 10 lub 13 cyfr)";

    public override bool IsValid(object? value)
    {
        if (value is not string s || string.IsNullOrWhiteSpace(s)) return true;

        var clean = s.Replace("-", "").Replace(" ", "");
        if (clean.Length != 10 && clean.Length != 13) return false;
        if (!clean.All(char.IsDigit)) return false;

        if (RequireChecksum && clean.Length == 13)
        {
            int sum = 0;
            for (int i = 0; i < 13; i++)
                sum += (clean[i] - '0') * (i % 2 == 0 ? 1 : 3);
            return sum % 10 == 0;
        }

        return true;
    }
}
