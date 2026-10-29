using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.AddItemToCollection
{
    public class AddItemToCollectionResponse
    {
        public Guid CollectionId { get; set; }
        public Guid ProductId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
