public class CreditCardValidationResult
{
    public bool IsValid { get; set; }
    public decimal ConfidenceScore { get; set; }
    public DateTime ValidatedAt { get; set; }

    public CardHolderData CardHolder { get; set; } = default!;
    public CardData Card { get; set; } = default!;
    public IssuerData Issuer { get; set; } = default!;
}

public class CardHolderData
{
    public string Name { get; set; } = default!;
}

public class CardData
{
    public string MaskedNumber { get; set; } = default!;
    public string ExpirationDate { get; set; } = default!;
    public string Brand { get; set; } = default!;
}

public class IssuerData
{
    public string Institution { get; set; } = default!;
    public string Country { get; set; } = default!;
}
