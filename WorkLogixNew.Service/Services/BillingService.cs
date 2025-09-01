using System.Net.Http.Json;
using WorkLogixNew.Core.DTOs;
using WorkLogixNew.Core.DTOs.Company;
using WorkLogixNew.Core.Interfaces.Services;

namespace WorkLogixNew.Service.Services
{
    public class BillingService : IBillingService
    {
        private readonly HttpClient _http;
        public BillingService(HttpClient http)
        {
            _http = http;
        }

        public async Task<CompanyDTO> CreateCompanyFromPaidRequestAsync(FinalizePaidRequestDTO request)
        {
            using var res = await _http.PostAsJsonAsync("https://log.ysprojector.co.il//api/companies/finalize-paid", request);
            if (!res.IsSuccessStatusCode)
            {
                var body = await res.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"External finalize-paid failed ({(int)res.StatusCode}). Body: {body}");
            }
            var company = await res.Content.ReadFromJsonAsync<CompanyDTO>();
            return company ?? throw new InvalidOperationException("External service returned empty company.");
        }
    }
}
