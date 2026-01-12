using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;

namespace Iacob_Darius_Lab8.Controllers
{
    public class MovieController : Controller
    {
        private readonly GrpcChannel channel;
        public MovieController()
        {
            //se va modifica portul corespunzator
            channel = GrpcChannel.ForAddress("https://localhost:7275");
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Recommend()
        {
            return View();
        }
    }
}
