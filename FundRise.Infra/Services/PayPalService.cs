using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FundRise.Core.DTOs;
using FundRise.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace FundRise.Infra.Services
{
    public class PayPalService : IPayPalService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public PayPalService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var baseUrl = _config["PayPal:BaseUrl"]
                ?? throw new InvalidOperationException("PayPal BaseUrl is missing.");

            var clientId = _config["PayPal:ClientId"]
                ?? throw new InvalidOperationException("PayPal ClientId is missing.");

            var clientSecret = _config["PayPal:ClientSecret"]
                ?? throw new InvalidOperationException("PayPal ClientSecret is missing.");

            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));

            using var request = new HttpRequestMessage(
                HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/v1/oauth2/token");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            request.Content = new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials"
                });

            using var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(
                    $"PayPal token request failed ({(int)response.StatusCode}).");

            using var document = JsonDocument.Parse(json);

            return document.RootElement
                .GetProperty("access_token").GetString()
                ?? throw new InvalidOperationException(
                    "PayPal did not return an access token.");
        }

        public async Task<(string OrderId, string ApprovalUrl)> CreateOrderAsync(
            decimal amount, int pledgeId)
        {
            var token = await GetAccessTokenAsync();

            var baseUrl = _config["PayPal:BaseUrl"]!.TrimEnd('/');
            var returnUrl = _config["PayPal:ReturnUrl"]
                ?? throw new InvalidOperationException("PayPal ReturnUrl is missing.");
            var cancelUrl = _config["PayPal:CancelUrl"]
                ?? throw new InvalidOperationException("PayPal CancelUrl is missing.");

            using var request = new HttpRequestMessage(
                HttpMethod.Post, $"{baseUrl}/v2/checkout/orders");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Add("PayPal-Request-Id", $"fundrise-pledge-{pledgeId}");

            request.Content = new StringContent(
                JsonSerializer.Serialize(new
                {
                    intent = "CAPTURE",
                    purchase_units = new[]
                    {
                        new
                        {
                            reference_id = pledgeId.ToString(),
                            custom_id = pledgeId.ToString(),
                            description = $"FundRise pledge #{pledgeId}",
                            amount = new
                            {
                                currency_code = "USD",
                                value = amount.ToString("F2",
                                    CultureInfo.InvariantCulture)
                            }
                        }
                    },
                    application_context = new
                    {
                        return_url = returnUrl,
                        cancel_url = cancelUrl,
                        user_action = "PAY_NOW"
                    }
                }),
                Encoding.UTF8,
                "application/json");

            using var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(
                    $"PayPal order creation failed ({(int)response.StatusCode}).");

            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            var orderId = root.GetProperty("id").GetString()
                ?? throw new InvalidOperationException("PayPal order ID is missing.");

            var approvalUrl = root.GetProperty("links")
                .EnumerateArray()
                .FirstOrDefault(link =>
                    link.GetProperty("rel").GetString() == "approve")
                .GetProperty("href")
                .GetString();

            if (string.IsNullOrWhiteSpace(approvalUrl))
                throw new InvalidOperationException(
                    "PayPal did not return an approval URL.");

            return (orderId, approvalUrl);
        }

        public async Task<PayPalCaptureResultDto> CaptureOrderAsync(
            string orderId)
        {
            var token = await GetAccessTokenAsync();
            var baseUrl = _config["PayPal:BaseUrl"]!.TrimEnd('/');

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{baseUrl}/v2/checkout/orders/{Uri.EscapeDataString(orderId)}/capture");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Add("PayPal-Request-Id", $"fundrise-capture-{orderId}");
            request.Content = new StringContent(
                "{}", Encoding.UTF8, "application/json");

            using var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(
                    $"PayPal capture request failed ({(int)response.StatusCode}).");

            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            var status = root.TryGetProperty("status", out var statusElement)
                ? statusElement.GetString() ?? "UNKNOWN"
                : "UNKNOWN";

            string? captureId = null;

            if (root.TryGetProperty("purchase_units", out var units) &&
                units.GetArrayLength() > 0 &&
                units[0].TryGetProperty("payments", out var payments) &&
                payments.TryGetProperty("captures", out var captures) &&
                captures.GetArrayLength() > 0 &&
                captures[0].TryGetProperty("id", out var idElement))
            {
                captureId = idElement.GetString();
            }

            return new PayPalCaptureResultDto
            {
                Status = status,
                CaptureId = captureId
            };
        }
        public async Task<string> RefundCaptureAsync(string captureId, int pledgeId)
        {
            if (string.IsNullOrWhiteSpace(captureId))
                throw new ArgumentException("CaptureId is required for refund.", nameof(captureId));

            var token = await GetAccessTokenAsync();
            var baseUrl = _config["PayPal:BaseUrl"]!.TrimEnd('/');

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{baseUrl}/v2/payments/captures/{Uri.EscapeDataString(captureId)}/refund");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Headers.Add("PayPal-Request-Id", $"fundrise-refund-{pledgeId}");
            request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

            using var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(
                    $"PayPal refund request failed ({(int)response.StatusCode}).");

            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            var status = root.TryGetProperty("status", out var statusElement)
                ? statusElement.GetString() ?? "UNKNOWN"
                : "UNKNOWN";

            if (!string.Equals(status, "COMPLETED", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"PayPal refund was not completed (status: {status}).");

            var refundId = root.TryGetProperty("id", out var idElement)
                ? idElement.GetString()
                : null;

            if (string.IsNullOrWhiteSpace(refundId))
                throw new InvalidOperationException(
                    "PayPal did not return a refund ID.");

            return refundId;
        }
    }
}