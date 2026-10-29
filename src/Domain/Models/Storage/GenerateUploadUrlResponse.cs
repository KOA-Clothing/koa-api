using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Storage
{
    public class GenerateUploadUrlResponse
    {
        public string UploadUrl { get; set; }
        public string FilePath { get; set; }
        public string PublicUrl { get; set; }
    }
}
