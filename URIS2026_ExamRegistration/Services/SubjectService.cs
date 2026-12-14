using System.Net;
using System.Net.Http.Json;
using URIS2026_ExamRegistration.DTOs;

namespace URIS2026_ExamRegistration.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly HttpClient _httpClient;

        public SubjectService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SubjectDTO?> GetById(Guid subjectId)
        {
            using var response = await _httpClient.GetAsync($"api/subjects/{subjectId}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SubjectDTO>();
        }
    }
}
