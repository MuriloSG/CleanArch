using CleanArch.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Application.Clients.Commands
{
    public class DeactivateClientCommand : IRequest<Client>
    {
        public Guid ClientId { get; set; }
    }
}
