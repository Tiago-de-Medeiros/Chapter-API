using ApiLivros.Models;
using ApiLivros.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiLivros.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly LivroRepository _repository;

    public LivrosController(LivroRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_repository.Listar());
        }
        catch (Exception)
        {
            return StatusCode(500, "Erro ao listar os livros.");
        }
    }

    [HttpGet("{id}")]
    public IActionResult BuscarPorId(int id)
    {
        try
        {
            Livro? livro = _repository.BuscarPorId(id);
            if (livro == null) return NotFound("Livro não encontrado.");
            return Ok(livro);
        }
        catch (Exception)
        {
            return StatusCode(500, "Erro ao buscar o livro.");
        }
    }
    
    [Authorize]
    [HttpPost]
    public IActionResult Cadastrar(Livro livro)
    {
        try
        {
            _repository.Cadastrar(livro);
            return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id }, livro);
        }
        catch (ArgumentException error)
        {
            return BadRequest(error.Message);
        }
        catch (Exception)
        {
            return StatusCode(500, "Erro ao cadastrar o livro.");
        }
    }

    [Authorize]
    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Livro livro)
    {
        try
        {
            if (!_repository.Atualizar(id, livro)) return NotFound("Livro não encontrado.");
            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(500, "Erro ao atualizar o livro.");
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public IActionResult Deletar(int id)
    {
        try
        {
            if (!_repository.Deletar(id)) return NotFound("Livro não encontrado.");
            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(500, "Erro ao deletar o livro.");
        }
    }
}