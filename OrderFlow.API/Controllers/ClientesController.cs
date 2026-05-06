using Microsoft.AspNetCore.Mvc;
using OrderFlow.API.Data;
using OrderFlow.API.Models;

namespace OrderFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Criar(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
            return Ok(cliente);
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_context.Clientes.ToList());
        }
    }
}
