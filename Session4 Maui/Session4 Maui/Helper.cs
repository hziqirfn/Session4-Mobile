using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Session4_Maui
{
    public class Helper
    {
        public static HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri("http://10.86.151.117:5000/api/v1/")
        };

        public static async Task<T?> get<T>(string url)
        {
            var req = await client.GetAsync(url);
            var content = await req.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(content,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }

        public static async Task<T?> post<T>(string url, object data)
        {
            try
            {
                var req = await client.PostAsJsonAsync(url, data);
                var content = await req.Content.ReadAsStringAsync();

                if (!req.IsSuccessStatusCode)
                {
                    Console.WriteLine("API ERROR: " + content);
                    return default;
                }

                return JsonSerializer.Deserialize<T>(content,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch (Exception ex)
            {
                return default;
            }
        }

        public static async Task<T> put<T>(string url, object data)
        {
            try
            {
                var req = await client.PutAsJsonAsync(url, data);
                var content = await req.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<T>(content);
            }
            catch (Exception ex)
            {
                return default;
            }
        }

        public static async Task<int> postres(string url, object data)
        {
            try
            {
                var req = await client.PostAsJsonAsync(url, data);
                return (int)req.StatusCode;
            }
            catch (Exception ex)
            {
                return default;
            }
        }
    }
}
