using Microsoft.EntityFrameworkCore;
using System.Linq;
using test.DAL;
using test.Models;
using test.NewFolder;

namespace test.Repo
{
     
    public class StudentRepo : IEntityRepository<Student> ,IDisposable
    {
        ITIDbContext dbContext;
        public StudentRepo(ITIDbContext _dbContext) 
        {
            dbContext = _dbContext;
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }
        public void Delete(int Id)
        {
            var s = dbContext.Students.Find(Id);
            dbContext.Students.Remove(s);
          //  DbContext.Students.Where(s => s.id == Id).ExecuteDelete(); this goes with delete directry do delete object that his id = Id from database
        }

        

        public Student Get(int Id)
        {
             var a =dbContext.Students.Include(s=>s.department).FirstOrDefault(s=>s.id==Id);
            return a;
        }

        public List<Student> GetAll()
        {
            return dbContext.Students.Include(s=>s.department).ToList();
        }

        public Student Insert(Student Student)
        {
            dbContext.Students.Add(Student);
            return Student;
        }

        public int Save()
        {
            return dbContext.SaveChanges();

        }

        public Student Update(Student Student)
        {
            dbContext.Students.Update(Student);
            return Student;  
        }
    }
}
