using Microsoft.EntityFrameworkCore;
using test.DAL;
using test.Models;
using test.NewFolder;

namespace test.Repo
{
    
    public class DepartmentRepo : IEntityRepository<Department>
    {


        ITIDbContext dbContext;
        public DepartmentRepo(ITIDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public void Delete(int Id)
        {
            var d = dbContext.Departments.Include(s => s.students).FirstOrDefault(d=>d.DepId==Id);
            if (d.students.Count == 0)
            {
                dbContext.Departments.Remove(d);
            }//hard delete
            else
            {
                d.Status = false;//Soft delete
                Update(d);
            }
        }

        public Department Get(int Id)
        {
            return dbContext.Departments.Where(d => d.Status == true).FirstOrDefault(d => d.DepId == Id);
        }

        public List<Department> GetAll()
        {
            return dbContext.Departments.Where(d=>d.Status).ToList();
        }

        public Department Insert(Department Department)
        {
            dbContext.Departments.Add(Department);
            return Department;
        }

        public int Save()
        {
            return dbContext.SaveChanges();

        }

        public Department Update(Department Department)
        {
            dbContext.Departments.Update(Department);
            return Department;
        }

    }
}

