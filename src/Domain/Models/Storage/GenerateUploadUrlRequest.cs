using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Storage
{
    public class GenerateUploadUrlRequest
    {
        public required string FileName { get; set; }
        public required string ContentType { get; set; }
        public required string Folder { get; set; }
    }
}
