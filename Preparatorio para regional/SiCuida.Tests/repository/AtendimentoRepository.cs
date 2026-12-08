// --- CÓDIGO FORNECIDO PARA O TESTE ---

// (Não é necessário implementar essas classes de entidade, apenas assuma que elas existem)
using System.Net.Sockets;

public class Atendimento { public int Id { get; set; } public int ProfissionalId { get; set; } public DateTime DataAgendada { get; set; } }

public class FakeDbSet<T> where T : class
{
    private readonly List<T> _data = new();

    public IReadOnlyList<T> Items => _data;

    public void Add(T item)
    {
        _data.Add(item);
    }

    public Task<bool> AnyAsync(Func<T, bool> predicate)
    {
        return Task.FromResult(_data.Any(predicate));
    }
}

public class SiCuidaDbContext // Simulação de um EF Core DbContext
{
    public virtual FakeDbSet<Atendimento> Atendimentos { get; set; }
    public virtual Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
}


// A CLASSE QUE VOCÊ DEVE TESTAR
public class AtendimentoRepository
{
    private readonly SiCuidaDbContext _context;

    public AtendimentoRepository(SiCuidaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Agenda um novo atendimento, aplicando regras de negócio.
    /// </summary>
    /// <returns>True se o agendamento foi bem-sucedido.</returns>
    public async Task<bool> AgendarAtendimentoAsync(Atendimento novoAtendimento)
    {
        // Regra 1: Não pode agendar no passado.
        if (novoAtendimento.DataAgendada < DateTime.Now)
        {
            throw new ArgumentException("Não é possível agendar um atendimento em uma data passada.");
        }

        // Regra 2: O profissional não pode ter outro atendimento no mesmo horário.
        var conflito = await _context.Atendimentos
            .AnyAsync(a => a.ProfissionalId == novoAtendimento.ProfissionalId && a.DataAgendada == novoAtendimento.DataAgendada);

        if (conflito)
        {
            throw new InvalidOperationException("O profissional já possui um atendimento neste horário.");
        }

        _context.Atendimentos.Add(novoAtendimento);
        await _context.SaveChangesAsync();
        return true;
    }
}