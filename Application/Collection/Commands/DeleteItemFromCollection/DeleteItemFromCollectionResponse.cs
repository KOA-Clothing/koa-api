using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.DeleteItemFromCollection
{
    public class DeleteItemFromCollectionResponse
    {
        public Guid CollectionId { get; set; }
        public Guid ProductId { get; set; }
        public DateTimeOffset DeletedAt { get; set; }
    }
}
