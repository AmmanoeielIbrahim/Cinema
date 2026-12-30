namespace Cinema.Shared.Setting
{
    public class PaymobSettings
    {
        public string BaseUrl { get; set; } = "https://accept.paymob.com";
        public string ApiKey { get; set; } = string.Empty;
        public string IframedId { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public string PublicKey { get; set; } = string.Empty;
        public string HmacSecret { get; set; } = string.Empty;
        public string CardIntegrationId { get; set; } = string.Empty;
        public string WalletIntegrationId { get; set; } = string.Empty;
        public string Currency { get; set; } = "EGP";
    }
}