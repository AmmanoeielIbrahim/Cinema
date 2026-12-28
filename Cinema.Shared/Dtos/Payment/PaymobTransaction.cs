using System.Text.Json.Serialization;

namespace Cinema.Shared.Dtos.Payment
{
    public sealed class PaymobTransaction
    {
        [JsonPropertyName("amount_cents")]
        public long AmountCents { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; } = null!;

        public string Currency { get; set; } = null!;

        [JsonPropertyName("error_occured")]
        public bool ErrorOccured { get; set; }

        [JsonPropertyName("has_parent_transaction")]
        public bool HasParentTransaction { get; set; }

        public long Id { get; set; }

        [JsonPropertyName("integration_id")]
        public int IntegrationId { get; set; }

        [JsonPropertyName("is_3d_secure")]
        public bool Is3DSecure { get; set; }

        [JsonPropertyName("is_auth")]
        public bool IsAuth { get; set; }

        [JsonPropertyName("is_capture")]
        public bool IsCapture { get; set; }

        [JsonPropertyName("is_refunded")]
        public bool IsRefunded { get; set; }

        [JsonPropertyName("is_standalone_payment")]
        public bool IsStandalonePayment { get; set; }

        [JsonPropertyName("is_voided")]
        public bool IsVoided { get; set; }

        public PaymobOrder Order { get; set; } = null!;
        public long Owner { get; set; }
        public bool Pending { get; set; }

        [JsonPropertyName("source_data")]
        public PaymobSourceData SourceData { get; set; } = null!;

        public bool Success { get; set; }
    }

    public record PaymobOrder(long Id);

    public class PaymobSourceData
    {
        public string Pan { get; set; } = null!;

        [JsonPropertyName("sub_type")]
        public string SubType { get; set; } = null!;

        public string Type { get; set; } = null!;
    }
}