using HomeFinish.Application.SubCategory.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HomeFinish.Application.SubCategory.Commands
{
    public class DeleteSubCategoryCommand : IRequest<List<SubCategoryResponseDto>>
    {
        public int SubCategoryId { get; set; }


        public DeleteSubCategoryCommand(int subCategoryId)
        {
            SubCategoryId = subCategoryId;
        }
    }
}