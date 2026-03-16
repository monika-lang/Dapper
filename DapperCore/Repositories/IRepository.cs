using System;
using System.Collections.Generic;
using System.Text;

namespace EFP48.DapperCore.Repositories
{
    public interface IRepository<T>
    {
        void CreateEntity(T entity);
        void UpdateEntity(T entity);
        void DeleteEntity(Guid Id);
        List<T> GetAll();
        T GetById(Guid Id);
    }
}
