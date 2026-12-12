using LocadoraGamesDomain.Base;
using LocadoraGamesRepository.Context;
using Microsoft.EntityFrameworkCore;

namespace LocadoraGamesRepository.Base
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly MyDBContext _db;

        public BaseRepository(MyDBContext db)
        {
            _db = db;
        }

        private void SalvarNoBanco()
        {
            try
            {
                _db.SaveChanges();
            }
            catch
            {
                _db.ChangeTracker.Clear();
                throw;
            }
        }

        public void Create(TEntity entity)
        {
            _db.Add(entity);
            SalvarNoBanco();
        }

        public TEntity? ReadById(int id, params string[] includes)
        {
            IQueryable<TEntity> query = _db.Set<TEntity>();

            foreach (var include in includes)
                query = query.Include(include);

            return query.FirstOrDefault(x => x.Id == id);
        }

        public IList<TEntity> ReadAll(params string[] includes)
        {
            IQueryable<TEntity> query = _db.Set<TEntity>();

            foreach (var include in includes)
                query = query.Include(include);

            return query.OrderBy(x => x.Id).ToList();
        }

        public void Update(TEntity entity)
        {
            _db.Update(entity);
            SalvarNoBanco();
        }

        public void Delete(int id)
        {
            var entity = ReadById(id);
            if (entity == null)
                return;

            _db.Remove(entity);
            SalvarNoBanco();
        }
    }
}
