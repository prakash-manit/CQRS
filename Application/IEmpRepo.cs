using Domain.Entitity;

namespace Application;

public interface IEmpRepo
{
    Task<ICollection<Emp>> GetAll();
    Task<Emp> GetEmpById(int empId);
    Task<Emp> AddEmp(Emp toCreate);
    Task<Emp> UpdateEmp(int empId, string name, string email);
    Task DeleteEmp(int empId);
};