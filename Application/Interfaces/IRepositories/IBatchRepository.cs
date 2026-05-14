using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHubSql.Domain.Entities;

namespace TechHubSql.Application.Interfaces.IRepositories
{
    public interface IBatchRepository
    {
        void AddToDb(Batch batch);
        Batch? GetBatch(string name);
        ICollection<Batch>? GetBatches();
        bool CheckBatch(string name);
    }
}