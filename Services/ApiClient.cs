using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using A8Etapa3OGLYGP.Models;

namespace A8Etapa3OGLYGP.Services
{
    public class ApiClient
    {
        private readonly HttpClient _http;
        private const string Base = "https://<tu-api>.azurewebsites.net/api/solicitudes"; // <- reemplaza

        public ApiClient(HttpClient http) => _http = http;

        public Task<List<Solicitud>?> GetAllAsync() => _http.GetFromJsonAsync<List<Solicitud>>(Base);
        public Task<HttpResponseMessage> CreateAsync(Solicitud s) => _http.PostAsJsonAsync(Base, s);
        public Task<HttpResponseMessage> UpdateAsync(Solicitud s) => _http.PutAsJsonAsync($"{Base}/{s.Id}", s);
        public Task<HttpResponseMessage> DeleteAsync(Guid id) => _http.DeleteAsync($"{Base}/{id}");
    }
}
