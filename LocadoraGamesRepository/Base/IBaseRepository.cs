using LocadoraGamesDomain.Base;

namespace LocadoraGamesRepository.Base
{
    public interface IBaseRepository<TEntity> where TEntity : IBaseEntity
    {
        void Create(TEntity entity);
        TEntity? ReadById(int id, params string[] includes);
        IList<TEntity> ReadAll(params string[] includes);
        void Update(TEntity entity);
        void Delete(int id);
    }
}
