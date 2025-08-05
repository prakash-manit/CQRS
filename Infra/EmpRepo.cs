using Application;
using Domain.Entitity;
using Microsoft.EntityFrameworkCore;

namespace Infra;

public class EmpRepo : IEmpRepo
{
    private readonly EmpDbContext _context;

    public EmpRepo(EmpDbContext context)
    {
        _context = context;
    }

    public async Task<Emp> AddEmp(Emp toCreate)
    {
        _context.Emp.Add(toCreate);
        await _context.SaveChangesAsync();

        return toCreate;
    }

    public async Task DeleteEmp(int empId)
    {
        var emp = _context.Emp
            .FirstOrDefault(p => p.Id == empId);

        if (emp is null) return;

        _context.Emp.Remove(emp);

        await _context.SaveChangesAsync();
    }

    public async Task<ICollection<Emp>> GetAll()
    {
        return await _context.Emp.ToListAsync();
    }

    public async Task<Emp> GetEmpById(int empId)
    {
        return await _context.Emp.FirstOrDefaultAsync(p => p.Id == empId);
    }

    public async Task<Emp> UpdateEmp(int empId, string name, string email)
    {
        var emp = await _context.Emp
            .FirstOrDefaultAsync(p => p.Id == empId);

        if (emp == null)
        {
            throw new ArgumentException($"Employee with ID {empId} not found.");
        }

        emp.Name = name;
        emp.Email = email;

        await _context.SaveChangesAsync();

        return emp;
    }
};