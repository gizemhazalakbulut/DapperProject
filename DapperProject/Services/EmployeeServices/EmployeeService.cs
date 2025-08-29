using Dapper;
using DapperProject.Context;
using DapperProject.Dtos.EmployeeDtos;

namespace DapperProject.Services.EmployeeServices
{
    public class EmployeeService : IEmployeeService
    {
        private readonly DapperContext _context;

        public EmployeeService(DapperContext context)
        {
            _context = context;
        }

        public async Task CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto)
        {
            string query = "INSERT INTO TblEmployee (Name, Surname, Salary) VALUES (@name, @surname, @salary)";
            var parameters = new DynamicParameters();
            parameters.Add("@name", createEmployeeDto.Name);
            parameters.Add("@surname", createEmployeeDto.Surname);
            parameters.Add("@salary", createEmployeeDto.Salary);
            var con = _context.CreateConnection(); // buraya git bağlantıyı hafızaya al
            await con.ExecuteAsync(query, parameters); // hafızadaki bağlantıyı kullan

        }

        public async Task DeleteEmployeeAsync(int id)
        {
            string query = "DELETE FROM TblEmployee WHERE EmployeeId = @p1";
            var parameters = new DynamicParameters();
            parameters.Add("@p1", id);
            var con = _context.CreateConnection();
            await con.ExecuteAsync(query, parameters);
        }

        public async Task<List<ResultEmployeeDto>> GetAllEmployeesAsync()
        {
            string query = " Select * From TblEmployee ";
            var con = _context.CreateConnection();
            var values = await con.QueryAsync<ResultEmployeeDto>(query);
            return values.ToList();

        }

        public async Task<GetEmployeeByIdDto> GetEmployeeByIdAsync(int id)
        {
            string query = " Select * From TblEmployee WHERE EmployeeId = @p1 ";
            var parameters = new DynamicParameters();
            parameters.Add("@p1", id);
            var con = _context.CreateConnection();
            var value = await con.QueryFirstAsync<GetEmployeeByIdDto>(query,parameters);
            return value;
        }

        public async Task<List<ResultEmployeeWithDepartmentDto>> GetEmployeeWithDepartmentsAsync()
        {
            string query = " Select Name,Surname,Salary,DepartmentName From TblEmployee Inner Join TblDepartment On TblEmployee.DepartmentId=TblDepartment.DepartmentId ";
            var con = _context.CreateConnection();
            var values = await con.QueryAsync<ResultEmployeeWithDepartmentDto>(query);
            return values.ToList();
        }

        public async Task UpdateEmployeeAsync(UpdateEmployeeDto updateEmployeeDto)
        {
            string query = " UPDATE TblEmployee SET Name = @name, Surname = @surname, Salary = @salary WHERE EmployeeId = @id ";
            var parameters = new DynamicParameters();
            parameters.Add("@name", updateEmployeeDto.Name);
            parameters.Add("@surname", updateEmployeeDto.Surname);
            parameters.Add("@salary", updateEmployeeDto.Salary);
            parameters.Add("@id", updateEmployeeDto.EmployeeId);
            var con = _context.CreateConnection();
            await con.ExecuteAsync(query, parameters);
        }
    }
}
