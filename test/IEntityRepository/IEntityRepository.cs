using test.Models;

namespace test.NewFolder
{
    public interface IEntityRepository<T>
    {
        List<T> GetAll();
        T Get(int Id);
        T Insert(T t);
        T Update(T t);
        void Delete(int Id);
        int Save();
    }
}
