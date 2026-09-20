using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.LinkDesign
{
    public class LinkDesignResponse
    {
        public Guid ProductId { get; set; }
        public Guid DesignId { get; set; }
        public bool Linked { get; set; }
    }
}
