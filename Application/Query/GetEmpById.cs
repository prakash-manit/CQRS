using Domain.Entitity;
using MediatR;

namespace Application.Query
{
    public class GetEmpById: IRequest<Emp>
    {
        public int Id { get; set; }
    }
}
