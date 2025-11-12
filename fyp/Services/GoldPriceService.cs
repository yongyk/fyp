using Newtonsoft.Json.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace fyp.Services
{
    public class GoldPriceService
    {
        private readonly HttpClient _httpClient;
		private readonly string _apiKey;
		public GoldPriceService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            // _httpClient = httpClient;
            _httpClient = httpClientFactory.CreateClient("GoldAPI");
			_apiKey = configuration["ApiKeys:GoldAPI"];


		}

		public async Task<decimal> GetGoldPriceAsync(string symbol = "XAU", string currency = "USD", string date = null)
        {
            string url = $"{symbol}/{currency}";
            if (!string.IsNullOrEmpty(date))
            {
                url += $"/{date}";
            }
            try
            {
                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var jsonDocument = JsonDocument.Parse(content);
                    var price = jsonDocument.RootElement.GetProperty("price").GetDecimal();
                    return price;
                }
                else if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    throw new Exception("API rate limit exceeded. Please try again later.");
                }
                else
                {
                    throw new Exception("Failed to fetch gold price.");
                }
            }
            catch (HttpRequestException ex)
            {
                // Handle other HTTP request exceptions
                throw new Exception("An error occurred while fetching the gold price.", ex);
            }
        }

    }
}
