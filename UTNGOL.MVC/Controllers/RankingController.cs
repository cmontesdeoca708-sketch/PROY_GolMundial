using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UTNGOL.Web.Services;

namespace UTNGOL.Web.Controllers
{
    public class RankingController : BaseController
    {
        private readonly ApuestasApiService _apuestasApi;

        public RankingController(ApuestasApiService apuestasApi)
        {
            _apuestasApi = apuestasApi;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var ranking = await _apuestasApi.ObtenerRankingAsync();
                return View(ranking);
            }
            catch (ApiException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<JsonElement>());
            }
        }
    }
}
