using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Application.Dtos;
using TechHubSql.Application.Interfaces.IRepositories;
using TechHubSql.Application.Interfaces.IServices;
using TechHubSql.Domain.Entities;
using TechHubSql.Infrastructure.Repositories;

namespace TechHubSql.Application.Sevices
{
    public class BatchService : IBatchService
    {
        IBatchRepository batchRepository = new BatchRepository();
        public BatchResponseModel? CreateBatch(BatchRequestModel batchRequest)
        {
            var batchExist = batchRepository.CheckBatch(batchRequest.Name);
            if (batchExist == null)return null;
            Batch batch = new Batch
            {
                Name = batchRequest.Name,
                ResumptionDate = batchRequest.ResumptionDate
            };
            batchRepository.AddToDb(batch);
            BatchResponseModel batchResponse = new BatchResponseModel(batch.Id, batch.Name, batch.ResumptionDate)
            {
                Name = batch.Name
            };
            return batchResponse;
        }

        public BatchResponseModel? GetBatch(string batchName)
        {
            var response = batchRepository.GetBatch(batchName);
            if (response == null) return null;
            return new BatchResponseModel(response.Id, response.Name, response.ResumptionDate);
        }

        public ICollection<BatchDto>? GetBatches()
        {
            ICollection<BatchDto> batches = new List<BatchDto>();
            var listOfBatches = batchRepository.GetBatches();
            foreach (var item in listOfBatches)
            {
                var batch = new BatchDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    ResumptionDate = item.ResumptionDate
                };
                batches.Add(batch);
            }
            return batches;
        }
    }
}