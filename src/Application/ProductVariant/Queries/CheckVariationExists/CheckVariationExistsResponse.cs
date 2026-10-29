using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Queries.CheckVariationExists
{
    public class CheckVariationExistsResponse
    {
        public bool IsExist { get; set; }
        public ProductVariantDto? Variant { get; set; }
    }
}
