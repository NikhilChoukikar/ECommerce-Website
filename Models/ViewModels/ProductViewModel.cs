using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Prevoyance__MachineTest.Models.ViewModels
{
    public class ProductViewModel
    { 
    public int ProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public string Image { get; set; }

    [Display(Name = "Upload Image")]
    public HttpPostedFileBase ImageFile { get; set; }

        public decimal? Price { get; set; } 
}
}