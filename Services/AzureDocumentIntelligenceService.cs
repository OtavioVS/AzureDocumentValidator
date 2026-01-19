using Azure;
using Azure.AI.DocumentIntelligence;

public class AzureDocumentIntelligenceService
{
    private readonly DocumentIntelligenceClient _client;

    public AzureDocumentIntelligenceService(IConfiguration configuration)
    {
        var endpoint = configuration["AzureDocumentIntelligence:Endpoint"];
        var apiKey = configuration["AzureDocumentIntelligence:ApiKey"];

        _client = new DocumentIntelligenceClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey)
        );
    }

    public async Task<CreditCardValidationResult> AnalyzeCreditCardAsync(string imageUrl)
    {
        var operation = await _client.AnalyzeDocumentAsync(
            WaitUntil.Completed,
            "prebuilt-creditCard",
            new Uri(imageUrl)
        );

        var document = operation.Value.Documents.FirstOrDefault();

        if (document == null)
            throw new InvalidOperationException("Nenhum cartão detectado.");

        // Helper seguro para leitura de strings
        string GetString(string fieldName)
        {
            if (!document.Fields.TryGetValue(fieldName, out var field))
                return null;
                
            if (field.FieldType != DocumentFieldType.String)
                return null;

            return field.ToString();
        }

        string MaskCardNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number) || number.Length < 4)
                return "****";

            return $"**** **** **** {number[^4..]}";
        }

        var cardNumber = GetString("CardNumber");

        return new CreditCardValidationResult
        {
            IsValid = true,
            ConfidenceScore = 0.95m,
            ValidatedAt = DateTime.UtcNow,

            CardHolder = new CardHolderData
            {
                Name = GetString("CardHolderName") ?? "NÃO IDENTIFICADO"
            },

            Card = new CardData
            {
                MaskedNumber = MaskCardNumber(cardNumber),
                ExpirationDate = GetString("ExpirationDate") ?? "N/A",
                Brand = GetString("PaymentNetwork") ?? "N/A"
            },

            Issuer = new IssuerData
            {
                Institution = GetString("Issuer") ?? "N/A",
                Country = GetString("CountryRegion") ?? "N/A"
            }
        };
    }
}
