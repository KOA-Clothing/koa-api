using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Storage
{
    public class GenerateUploadUrlResponse
    {
        public required string UploadUrl { get; set; }
        public required string FilePath { get; set; }
        public required string PublicUrl { get; set; }
    }
}
