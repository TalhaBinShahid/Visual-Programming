namespace DotNetWebAPI.Repository
{
    public interface IDataRepository<TEntity>
    {
        IEnumerable<TEntity> GetAll();
        TEntity GetById(int id);
        void add(TEntity entity);
        void update(TEntity entity, TEntity dbEntity);

        void delete(TEntity entity);
    }
}
