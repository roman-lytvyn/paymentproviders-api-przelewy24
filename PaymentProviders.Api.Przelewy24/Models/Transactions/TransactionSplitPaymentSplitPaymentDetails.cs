using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionSplitPaymentSplitPaymentDetails
{
    /// <summary>VAT amount</summary>
    [JsonProperty("vatAmount")]
    public long? VatAmount { get; set; }

    /// <summary>Invoice number</summary>
    [JsonProperty("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    /// <summary>Tax identification number</summary>
    [JsonProperty("nip")]
    public string? Nip { get; set; }

    /// <summary>International Bank Account Number (IBAN).</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }
}
