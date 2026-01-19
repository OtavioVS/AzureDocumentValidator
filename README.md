# Azure Document Intelligence – Credit Card Validation API

## Overview

This project demonstrates a **real-world integration with Azure Document Intelligence** (formerly Form Recognizer) to analyze images of credit cards and extract structured information such as cardholder name, card number, expiration date, issuing institution, and payment network.

The solution showcases how to:
- Upload images to **Azure Blob Storage**
- Analyze documents using **Azure Document Intelligence (prebuilt-creditCard model)**
- Map the analysis results into strongly typed DTOs
- Expose the functionality through clean **ASP.NET Core Web API endpoints**

The project is designed for educational and architectural reference purposes, focusing on correct SDK usage, best practices, and production-ready patterns.

---

## Architecture Overview

1. **Client uploads an image** (credit card photo)
2. Image is stored in **Azure Blob Storage**
3. The Blob URL is sent to **Azure Document Intelligence**
4. Azure analyzes the image using the `prebuilt-creditCard` model
5. The response is mapped to a custom DTO
6. The API returns a normalized validation result

---

## Technologies Used

- **.NET 8 / ASP.NET Core Web API**
- **Azure Blob Storage** (image storage)
- **Azure Document Intelligence SDK** (`Azure.AI.DocumentIntelligence`)
- **C#**
- **RESTful API design**
- **DTO-based domain modeling**

---

## Azure Services

### Azure Blob Storage
Used to store uploaded images securely. The Document Intelligence service accesses the image via:
- Public Blob URL **or**
- Blob URL with **SAS Token** (recommended for production)

### Azure Document Intelligence
Used to analyze documents and extract structured data using the built-in model:

- **Model:** `prebuilt-creditCard`
- **Capabilities:**
  - Cardholder name detection
  - Card number extraction
  - Expiration date detection
  - Issuer identification
  - Payment network recognition

---

## API Endpoints

### 1. Upload File to Azure Blob Storage

**POST** `/uploadFileAzureBlob`

Uploads an image file to Azure Blob Storage and returns its accessible URL.

**Request:**
- `multipart/form-data`
- Field: `file`

**Response:**
```json
{
  "blobUrl": "https://<storage-account>.blob.core.windows.net/<container>/<file>"
}
```

---

### 2. Validate Credit Card Image

**POST** `/validate-credit-card`

Sends an image URL to Azure Document Intelligence for analysis and returns a structured validation result.

**Request Body:**
```json
{
  "imageUrl": "https://<blob-url>"
}
```

**Response Example:**
```json
{
  "isValid": true,
  "confidenceScore": 0.95,
  "validatedAt": "2026-01-18T12:00:00Z",
  "cardHolder": {
    "name": "JOHN DOE"
  },
  "card": {
    "maskedNumber": "**** **** **** 1234",
    "expirationDate": "12/28",
    "brand": "Visa"
  },
  "issuer": {
    "institution": "Bank Name",
    "country": "US"
  }
}
```

---

## Data Mapping Strategy

The API maps the raw `DocumentIntelligence` response to custom DTOs, ensuring:
- Strong typing
- Safe access to fields
- Graceful handling of missing or low-confidence data

The SDK-specific `DocumentField` accessors are used correctly:
- `AsString()`
- `AsDate()`
- `ValueType` checks

---

## Security Considerations

- Avoid public Blob containers in production
- Prefer **SAS tokens with expiration**
- Validate file types and sizes on upload
- Do not log sensitive card data
- Always return masked card numbers

---

## Purpose of This Repository

This repository exists to:
- Demonstrate **correct usage of Azure Document Intelligence SDK**
- Serve as a reference for **document analysis pipelines**
- Provide a clean example of **Azure + ASP.NET Core integration**
- Highlight common pitfalls and SDK changes

---

## Disclaimer

This project is intended for **educational and demonstration purposes only**.
It does not replace PCI-DSS compliant payment processing solutions and should not be used to store or process real credit card data in production without proper security and compliance measures.

---

## License

MIT License

