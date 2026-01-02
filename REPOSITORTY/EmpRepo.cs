using EMPCRUD.Dbcontext;
using EMPCRUD.MODEL;
using Microsoft.EntityFrameworkCore;
using System.Collections.Immutable;
using System.Linq;

namespace EMPCRUD.REPOSITORTY
{
    public class EmpRepo : IEmp
    { 
        //dependancy injection
        private readonly AppDbContext _dbContext;
        public EmpRepo(AppDbContext DbContext)
        {
            _dbContext= DbContext;
        }
        public async Task<bool> CreateEmp(employee emp)
        {

            await _dbContext.employees.AddAsync(emp);
           return await _dbContext.SaveChangesAsync()>0;
            
        }

        public async Task<bool> DeleteEmp(int EmpId)
        {

          var emp=  await _dbContext.employees.FindAsync(EmpId);
            if (emp != null)
            {
                _dbContext.employees.Remove(emp);
                await _dbContext.SaveChangesAsync();
            }
            return true;
        }

        public async Task<List<employee>> getallemployee()
        {
            return await _dbContext.employees.ToListAsync();
        }


        public async Task<employee> GetEmployeeById(int EmpId)
        {
           return await _dbContext.employees.FindAsync( EmpId);
           
        }

        public async Task<bool> UpdateEmp(employee emp)
        {
            var ExistingEmp = await _dbContext.employees.FirstOrDefaultAsync(e => e.EmpId == emp.EmpId);
            if(ExistingEmp == null)
            return false;

            ExistingEmp.Name = emp.Name;
            ExistingEmp.salary = emp.salary;
            ExistingEmp.Role = emp.Role;

            _dbContext.employees.Update(ExistingEmp);
            await _dbContext.SaveChangesAsync();
            return true;

        }
    }
}
