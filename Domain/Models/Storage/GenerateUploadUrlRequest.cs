using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Storage
{
    public class GenerateUploadUrlRequest
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string Folder { get; set; }
    }
}
