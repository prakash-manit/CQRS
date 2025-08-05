using Application.Query;
using Domain.Entitity;
using MediatR;

namespace Application.QueryHandler
{
    public class GetEmpByIdHandler: IRequestHandler<GetEmpById, Emp>
    {
        private readonly IEmpRepo _empRepo;
        public GetEmpByIdHandler(IEmpRepo empRepo)
        {
            _empRepo = empRepo;
        }
        public async Task<Emp> Handle(GetEmpById request, CancellationToken cancellationToken)
        {
            return await _empRepo.GetEmpById(request.Id);
        }
    }
}
