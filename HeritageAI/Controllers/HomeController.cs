using System.Diagnostics;
using HeritageAI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace HeritageAI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public async Task<IActionResult> GenerateFeiYiImage(string prompt)
        {
            string apiKey = "3df979a0-49cb-4822-81e5-17c016070f21"; // 你的API Key
            string modelId = "doubao-seedream-4-5-251128"; // 模型ID
            string apiUrl = "https://ark.cn-beijing.volces.com/api/v3/images/generations"; // 图片接口

            if (string.IsNullOrEmpty(prompt))
            {
                return Json(new { success = false, message = "❌ 请输入创作需求！" });
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                    var requestData = new
                    {
                        model = modelId,
                        prompt = prompt,
                        n = 1,
                        size = "1920x1920", // 修复：改为1920x1920（满足≥3686400像素）
                        response_format = "url"
                    };

                    string jsonRequest = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return Json(new { success = false, message = $"❌ 服务失败：{response.StatusCode}，详情：{responseContent}" });
                    }

                    dynamic result = JsonConvert.DeserializeObject(responseContent);
                    string imageUrl = result.data[0].url;

                    return Json(new { success = true, imageUrl = imageUrl });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"❌ 服务器错误：{ex.Message}" });
            }
        }
    }
}