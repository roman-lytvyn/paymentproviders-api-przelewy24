using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Przelewy24.Models;

public class TransactionRequestBody1
{
    /// <summary>Store ID</summary>
    [JsonProperty("merchantId")]
    public long? MerchantId { get; set; }

    /// <summary>Store ID (merchant ID by default)</summary>
    [JsonProperty("posId")]
    public long? PosId { get; set; }

    /// <summary>Unique identifier from the merchant's system</summary>
    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>Transaction amount expressed in grosz, e.g. <c>1.23 PLN = 123</c>.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Currency code compliant with ISO 4217, e.g. <c>PLN</c>.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Transaction description</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Customer's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Customer's full name</summary>
    [JsonProperty("client")]
    public string? Client { get; set; }

    /// <summary>Customer's address</summary>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>Customer postal code</summary>
    [JsonProperty("zip")]
    public string? Zip { get; set; }

    /// <summary>Customer city</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Country codes compliant with ISO 3166-1 alpha-2, e.g. <c>PL</c>, <c>DE</c>.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Customer's phone number in the format <c>481321132123</c>.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>One of the following language codes compliant with ISO 639-1: bg, cs, de, en, es, fr, hr, hu, it, nl, pl, pt, se, sk, ro</summary>
    /// <seealso cref="PaymentLanguage"/>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>Payment method identifier. The list of methods is available in the panel or through the API.</summary>
    [JsonProperty("method")]
    public long? Method { get; set; }

    /// <summary>Return URL after the transaction is completed</summary>
    [JsonProperty("urlReturn")]
    public string? UrlReturn { get; set; }

    /// <summary>URL to which the transaction status is sent</summary>
    [JsonProperty("urlStatus")]
    public string? UrlStatus { get; set; }

    /// <summary>Time limit for completing the transaction, in minutes: <c>0</c> means no limit, and the maximum value is <c>99</c>.</summary>
    [JsonProperty("timeLimit")]
    public long? TimeLimit { get; set; }

    /// <summary>Payment channel bitmask. To enable multiple channels, add their values together. Example: bank transfers (<c>2</c>) + traditional transfer (<c>4</c>) = <c>6</c> Available bit values: Value Description <c>1</c> cards + Apple Pay + Google Pay <c>2</c> bank transfers <c>4</c> traditional transfer <c>8</c> N/A <c>16</c> all 24/7 methods - makes all payment methods available <c>32</c> use advance payment <c>64</c> pay-by-link methods only <c>128</c> installment methods <c>256</c> wallets <c>4096</c> cards <c>8192</c> BLIK <c>16384</c> all methods except BLIK Note: To enable multiple channels simultaneously, add their values together.</summary>
    [JsonProperty("channel")]
    public long? Channel { get; set; }

    /// <summary>This parameter determines whether the user is redirected back to the store immediately after making the payment or only after the transaction result (including payment confirmation) has arrived. Read more</summary>
    [JsonProperty("waitForResult")]
    public bool? WaitForResult { get; set; }

    /// <summary>Acceptance of the Przelewy24 terms and conditions: false - display the consent on the P24 page (default), true - consent has been granted; do not display it. When sending the value “true”, the Partner's website must include consent with the following wording: “I declare that I have read and accept the terms and conditions and the information obligation of the Przelewy24 service.” The words terms and conditions and information obligation must link to the pages containing these documents. The checkbox must not be selected by default.</summary>
    [JsonProperty("regulationAccept")]
    public bool? RegulationAccept { get; set; }

    /// <summary>Delivery or shipping cost.</summary>
    [JsonProperty("shipping")]
    public long? Shipping { get; set; }

    /// <summary>Description displayed in the transfer title. Allowed characters: <c>[a-z A-Z 0-9 ęółśążźćńĘÓŁŚĄŻŹĆŃ . /\ :- ]</c>.</summary>
    [JsonProperty("transferLabel")]
    public string? TransferLabel { get; set; }

    /// <summary>Sending this parameter is required when using SDK libraries. Set mobileLib to 1 and use the sdkVersion parameter to specify the version of the library to be used.</summary>
    [JsonProperty("mobileLib")]
    public long? MobileLib { get; set; }

    /// <summary>Mobile library version. Specifies whether the transaction is processed on a mobile device.</summary>
    [JsonProperty("sdkVersion")]
    public string? SdkVersion { get; set; }

    /// <summary>Parameter checksum: {"sessionId":"str","merchantId":int,"amount":int,"currency":"str","crc":"str"} Calculated using the SHA-384 algorithm IMPORTANT! When using the <c>json_encode</c> function, apply the following flags: "JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES"</summary>
    [JsonProperty("sign")]
    public string? Sign { get; set; }

    /// <summary>Character encoding system: ISO-8859-2, UTF-8, Windows-1250</summary>
    [JsonProperty("encoding")]
    public string? Encoding { get; set; }

    /// <summary>Special parameter required for certain payment processes, e.g. BLIK and one-click cards.</summary>
    [JsonProperty("methodRefId")]
    public string? MethodRefId { get; set; }

    /// <summary>Cart</summary>
    [JsonProperty("cart")]
    public List<CartParameters>? Cart { get; set; }

    /// <summary>A set of additional data concerning the transaction and the payer.</summary>
    [JsonProperty("additional")]
    public AdditionalProperties? Additional { get; set; }
}
