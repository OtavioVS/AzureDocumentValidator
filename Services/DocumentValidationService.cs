public static class DocumentValidationService
{
    public static CreditCardValidationResult ValidateCreditCard()
    {
        // Mock fixo, mas realista
        return new CreditCardValidationResult
        {
            IsValid = true,
            ConfidenceScore = 0.96m,
            ValidatedAt = DateTime.UtcNow,

            CardHolder = new CardHolderData
            {
                Name = "JOÃO DA SILVA"
            },

            Card = new CardData
            {
                MaskedNumber = "**** **** **** 1234",
                ExpirationDate = "08/2028",
                Brand = "VISA"
            },

            Issuer = new IssuerData
            {
                Institution = "Banco Exemplo",
                Country = "BR"
            }
        };
    }
}
