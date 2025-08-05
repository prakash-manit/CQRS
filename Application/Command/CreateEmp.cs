using Domain.Entitity;
using MediatR;

namespace Application.Command
{
    public class CreateEmp: IRequest<Emp>
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
    }
}



