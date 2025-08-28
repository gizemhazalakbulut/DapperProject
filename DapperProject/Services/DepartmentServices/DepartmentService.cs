using Dapper;
using DapperProject.Context;
using DapperProject.Dtos.DepartmentDtos;

namespace DapperProject.Services.DepartmentServices
{
    public class DepartmentService : IDepartmentService
    {
        private readonly DapperContext _context;

        public DepartmentService(DapperContext context)
        {
            _context = context;
        }

        public async Task CreateDepartmentAsync(CreateDepartmentDto createDepartmentDto)
        {
            string query = "Insert Into TblDepartment (DepartmentName) Values (@departmentName)";
            var parameters = new DynamicParameters();
            parameters.Add("@departmentName", createDepartmentDto.DepartmentName);
            var con = _context.CreateConnection();
            await con.ExecuteAsync(query, parameters);
        }

        public async Task DeleteDepartmentAsync(int id)
        {
            string query = "DELETE FROM TblDepartment WHERE DepartmentId = @p1";
            var parameters = new DynamicParameters();
            parameters.Add("@p1", id);
            var con = _context.CreateConnection();
            await con.ExecuteAsync(query, parameters);
        }

        public async Task<List<ResultDepartmentDto>> GetAllDepartmentAsync()
        {
            string query = " Select * From TblDepartment ";
            var con = _context.CreateConnection();
            var values = await con.QueryAsync<ResultDepartmentDto>(query);
            return values.ToList();
        }

        public async Task<GetDepartmentByIdDto> GetDepartmentByIdAsync(int id)
        {
            string query = " Select * From TblDepartment WHERE DepartmentId = @p1 ";
            var parameters = new DynamicParameters();
            parameters.Add("@p1", id);
            var con = _context.CreateConnection();
            var value = await con.QueryFirstAsync<GetDepartmentByIdDto>(query, parameters);
            return value;
        }

        public async Task UpdateDepartmentAsync(UpdateDepartmentDto updateDepartmentDto)
        {
            string query = " UPDATE TblDepartment SET DepartmentName = @departmentName WHERE DepartmentId = @id ";
            var parameters = new DynamicParameters();
            parameters.Add("@departmentName", updateDepartmentDto.DepartmentName);
            parameters.Add("@id", updateDepartmentDto.DepartmentId);
            var con = _context.CreateConnection();
            await con.ExecuteAsync(query, parameters);
        }
    }
}
