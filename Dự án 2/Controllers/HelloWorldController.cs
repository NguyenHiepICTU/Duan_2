using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace Dự_án_2.Controllers
{
    public class HelloWorldController : Controller
    {
        public String Index()
        {
            return "This is my default action...";
        }
        public string Welcome(string name, int numTimes = 1)
        {
            return HtmlEncoder.Default.Encode($"Hello {name}, Numtimes is: {numTimes}");
        }
    }
}
