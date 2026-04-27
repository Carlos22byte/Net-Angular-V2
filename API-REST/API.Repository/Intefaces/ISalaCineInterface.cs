using API.Domain.Entities;

namespace API.Repository.Intefaces
{
    public interface ISalaCineInterface
    {
        Task<List<SalaCine>> GetAll();
    }
}
