using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Prevoyance__MachineTest.Models.ViewModels
{
        public class CartItemViewModel
        {
        [Key]
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }

        public decimal TotalPrice { get; set; }
    }

    }
