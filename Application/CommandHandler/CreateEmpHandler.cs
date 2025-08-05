using Application;
using Application.Command;
using Domain.Entitity;
using MediatR;
public class CreateEmpHandler : IRequestHandler<CreateEmp, Emp>
{
    private readonly IEmpRepo _empRepo;
    public CreateEmpHandler(IEmpRepo empRepo)
    {
        _empRepo = empRepo;
    }
    public async Task<Emp> Handle(CreateEmp request, CancellationToken cancellationToken)
    {
        var emp = new Emp
        {
            Name = request.Name ?? string.Empty,
            Email = request.Email ?? string.Empty
        };
     
        return await _empRepo.AddEmp(emp);
    }
}

