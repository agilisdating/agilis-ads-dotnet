using System.Text.Json.Serialization;

namespace Agilis.Ads;

/// <summary>The result of <see cref="BalanceResource.AddTestFundsAsync"/>: the free test funds added and the new Test balances.</summary>
public sealed class TestFundsResult : AgilisResponse
{
    /// <summary>The amount of free test funds added, in <see cref="Currency"/>.</summary>
    [JsonPropertyName("amount_added")]
    public decimal? AmountAdded { get; set; }

    /// <summary>The organisation's billing currency.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>Your Test balance after the funds were added.</summary>
    [JsonPropertyName("balance")]
    public decimal? Balance { get; set; }

    /// <summary>The organisation's Test balance after the funds were added: the total of everyone's Test balances.</summary>
    [JsonPropertyName("organisation_balance")]
    public decimal? OrganisationBalance { get; set; }

    /// <summary>The API's message.</summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
