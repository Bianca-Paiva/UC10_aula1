using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UC10_aula1.Data;
using UC10_aula1.Model;

namespace UC10_aula1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnderecoController : ControllerBase
    {
        private readonly AppDbContext _enderecoDbContext;

        public EnderecoController(AppDbContext context)
        {
            _enderecoDbContext = context;
        }

        [HttpGet("GetAllEnderecos")]
        public async Task<IActionResult> GetAllEnderecos()
        {
            List<Endereco> ListaEnderecos = await _enderecoDbContext.Endereco.ToListAsync();
            return Ok(ListaEnderecos);

       
        }

        [HttpPost("Criar endereco")]
        public async Task<IActionResult> CriarEndereco([FromBody] Endereco dadosEndereco){
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Usuario? usuarioEncontrado = await _enderecoDbContext.Usuario.FirstOrDefaultAsync(usuario => usuario.Id == dadosEndereco.UsuarioId);

            if (usuarioEncontrado == null)
            {
                return NotFound($"Cliente com ID {dadosEndereco.UsuarioId} não encontrado.");
            }

            Endereco novoEndereco = new Endereco
            {
                Logradouro = dadosEndereco.Logradouro,
                Numero = dadosEndereco.Numero,
                Complemento = dadosEndereco.Complemento,
                Bairro = dadosEndereco.Bairro,
                Cidade = dadosEndereco.Cidade,
                Estado = dadosEndereco.Estado,
                CEP= dadosEndereco.Cidade,
                TipoEndereco = dadosEndereco.TipoEndereco,
                UsuarioId = dadosEndereco.UsuarioId,
            };
       
            _enderecoDbContext.Endereco.Add(novoEndereco);
            int resultadoInsercao = await _enderecoDbContext.SaveChangesAsync();

            if (resultadoInsercao > 0)
                return Created();

            return BadRequest("Endereço não foi registrado!");
        }
    }
}