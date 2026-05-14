using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IServices
{
    public interface IBatchService
    {
        BatchResponseModel? CreateBatch(BatchRequestModel batchRequest);
        BatchResponseModel? GetBatch(string batchName);
        ICollection<BatchDto>? GetBatches();
    }
}