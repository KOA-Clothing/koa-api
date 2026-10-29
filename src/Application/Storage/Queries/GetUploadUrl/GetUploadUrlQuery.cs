using Domain.Behaviors;
using Domain.Models.Storage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Storage.Queries.GetUploadUrl
{
    public record GetUploadUrlQuery(
        string FileName,
        string? Folder
    ) : IRequest<Result<GenerateUploadUrlResponse>>;
}