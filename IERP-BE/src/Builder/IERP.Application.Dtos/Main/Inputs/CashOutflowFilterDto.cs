using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Main.Inputs
{
    public class CashOutflowFilterDto : TemplateUploadFilterDto
    {
        public Guid? CreatedUserId { get; set; }

        public Guid? ShoppingCentreId { get; set; }
    }
}
