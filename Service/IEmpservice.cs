using EMPCRUD.MODEL;

namespace EMPCRUD.Service
{
    public interface IEmpservice
    {
        Task<bool> CreateEmpAsync(employee emp);
        Task<bool> DeleteEmpAsync(int EmpId);
        Task<bool> UpdateEmpAsync(employee emp);

        Task<employee> GetEmployeeByIdAsync(int empId);
        Task<List<employee>> getallemployeeAsync();

    }
}
