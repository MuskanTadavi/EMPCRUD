using EMPCRUD.MODEL;

namespace EMPCRUD.REPOSITORTY
{
    public interface IEmp
    {

        Task<bool> CreateEmp(employee emp);
        Task<bool> DeleteEmp(int EmpId);
        Task<bool> UpdateEmp(employee emp);

        Task<employee>GetEmployeeById(int empId);
        Task<List<employee>> getallemployee();

    }
}
