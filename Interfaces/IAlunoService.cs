using Hexagonal.Models;

namespace Hexagonal.Interfaces;

public interface IAlunoService
{
    Task<IEnumerable<Aluno>> GetAllAsync();
    
    Task<Aluno> GetByIdAsync(Guid id);
    
    Task<Aluno> CreateAsync(Aluno aluno);

}