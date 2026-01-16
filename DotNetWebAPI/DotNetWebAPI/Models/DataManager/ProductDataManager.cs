using DotNetWebAPI.Models.Entities;
using DotNetWebAPI.Repository;

namespace DotNetWebAPI.Models.DataManager
{
    public class ProductDataManager : IDataRepository<Product>
    {
        private readonly ApplicationDbContext _context;

        public ProductDataManager(ApplicationDbContext app)
        {
            this._context = app;
        }
        public void add(Product entity)
        {
            _context.Products.Add(entity);
            _context.SaveChanges();
        }

        public void delete(Product entity)
        {
            _context.Products.Remove(entity);
            _context.SaveChanges();
        }

        public IEnumerable<Product> GetAll()
        {
            return _context.Products.ToList();  
        }

        public Product GetById(int id)
        {
            return _context.Products.FirstOrDefault(e => e.Id == id);
        }

        public void update(Product entity, Product dbEntity)
        {
            dbEntity.Name=entity.Name;
            dbEntity.Description=entity.Description;
            dbEntity.Price=entity.Price;
            _context.SaveChanges();
        }
    }
}
