using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TransferenciaArchivos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArchivosController : ControllerBase
    {

        [HttpGet(Name = "TraerTodos")]
        public IEnumerable<List<string>> Get()
        {
            List<string> list = new List<string>();
            list.Add("archivo 1");
            yield return list;
        }

      
    }
}
