using FluentValidation;
using LocadoraGamesDomain.Base;

namespace LocadoraGamesService.Base
{
    public interface IBaseService<TEntity> where TEntity : IBaseEntity
    {
        void Create<TValidator>(TEntity entity) where TValidator : AbstractValidator<TEntity>;
        TEntity? ReadById(int id, params string[] includes);
        IList<TOutput> ReadAll<TOutput>(params string[] includes) where TOutput : class;
        void Update<TValidator>(TEntity entity) where TValidator : AbstractValidator<TEntity>;
        void Delete(int id);
    }
}
