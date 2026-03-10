using Hexagonal.Interfaces;
using Hexagonal.Models;
using Microsoft.AspNetCore.Mvc;

namespace Hexagonal.Controllers;

[ApiController]
[Route("/aluno")]
public class AlunoController : ControllerBase
{
    private readonly IAlunoService _alunoService;

    public AlunoController(IAlunoService alunoService)
    {
        _alunoService = alunoService;
    }

   
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Aluno>>> GetAll()
    {
        var alunos = await _alunoService.GetAllAsync();
        return Ok(alunos);
    }

   
    [HttpGet("{id}")]
    public async Task<ActionResult<Aluno>> GetById(Guid id)
    {
        var aluno = await _alunoService.GetByIdAsync(id);
        
        if (aluno == null)
            return NotFound();
            
        return Ok(aluno);
    }

    /// <summary>
    /// Faça o input apenas de FirstName, LastName, Email, Matricula e BirthDate
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Aluno>> Create(Aluno aluno)
    {
        try
        {
            var novoAluno = await _alunoService.CreateAsync(aluno);
            return CreatedAtAction(nameof(GetById), new { id = novoAluno.Id }, novoAluno);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
