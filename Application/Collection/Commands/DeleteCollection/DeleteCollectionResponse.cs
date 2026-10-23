using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.DeleteCollection
{
    public class DeleteCollectionResponse
    {
        public Guid CollectionId { get; set; }
        public DateTimeOffset DeletedAt { get; set; }
    }
}
