using EMPCRUD.MODEL;
using EMPCRUD.REPOSITORTY;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace EMPCRUD.Service
{
    public class EmpService : IEmpservice
    {
        private readonly IEmp _empRepo;

        public EmpService(IEmp empRepo)
        {
            _empRepo = empRepo;
        }

        public async Task<bool> CreateEmpAsync(employee emp)
        {
            if (emp == null)
                return false;
            return await _empRepo.CreateEmp(emp);
        }

        public async Task<bool> DeleteEmpAsync(int EmpId)
        {
            if (EmpId <= 0)
                throw new ArgumentException("Invalid employee id");
           return await _empRepo.DeleteEmp(EmpId);


        }

        public async Task<List<employee>> getallemployeeAsync()
        {
           var emp= await _empRepo.getallemployee();
            return emp;
        }

        public  async Task<employee> GetEmployeeByIdAsync(int empId)
        {
            if (empId <= 0)
                throw new ArgumentException("Invalid employee id");

            var employee = await _empRepo.GetEmployeeById(empId);

            if (employee == null)
                throw new KeyNotFoundException($"Employee with id {empId} not found");

            return employee;
        }

        public  async Task<bool> UpdateEmpAsync(employee emp)
        {
            if (emp == null || emp.EmpId <= 0)
                return false;

            return await _empRepo.UpdateEmp(emp);
        }
    }
}
