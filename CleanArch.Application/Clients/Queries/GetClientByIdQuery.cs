using CleanArch.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Application.Clients.Queries
{
    public class GetClientByIdQuery : IRequest<Client>
    {
        public Guid ClientId { get; set; }
    }
}
