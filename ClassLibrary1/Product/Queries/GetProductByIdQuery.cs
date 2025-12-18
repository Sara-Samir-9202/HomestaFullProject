using HomeFinish.Application.Product.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Product.Queries
{
    public record GetProductByIdQuery (int Id): IRequest<ProductDTO>
    {
        //public int Id { get; set; }

    }
}
