using AutoMapper;
using FluentValidation;
using LocadoraGamesDomain.Base;
using LocadoraGamesRepository.Base;

namespace LocadoraGamesService.Base
{
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : IBaseEntity
    {
        private readonly IBaseRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public BaseService(IBaseRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        private void Validar<TValidator>(TEntity entity) where TValidator : AbstractValidator<TEntity>
        {
            var validator = Activator.CreateInstance<TValidator>();
            validator.ValidateAndThrow(entity);
        }

        public void Create<TValidator>(TEntity entity) where TValidator : AbstractValidator<TEntity>
        {
            Validar<TValidator>(entity);
            _repository.Create(entity);
        }

        public TEntity? ReadById(int id, params string[] includes)
        {
            return _repository.ReadById(id, includes);
        }

        public IList<TOutput> ReadAll<TOutput>(params string[] includes) where TOutput : class
        {
            var lista = _repository.ReadAll(includes);

            if (typeof(TOutput) == typeof(TEntity))
                return lista.Cast<TOutput>().ToList();

            return _mapper.Map<IList<TOutput>>(lista);
        }

        public void Update<TValidator>(TEntity entity) where TValidator : AbstractValidator<TEntity>
        {
            Validar<TValidator>(entity);
            _repository.Update(entity);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}
