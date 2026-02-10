using Microsoft.EntityFrameworkCore;
using MvcEFDepartamentos.Data;
using MvcEFDepartamentos.Models;

namespace MvcEFDepartamentos.Repositories
{
    public class RepositoryDepartamento
    {
        private DepartamentoContext context;
        public RepositoryDepartamento(DepartamentoContext context)
        {
            this.context = context;
        }
        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            var consulta = from datos in this.context.Departamentos
                           select datos;

            return await consulta.ToListAsync();
        }
        public async Task<Departamento> FindDepartamentoAsync(int dept_no)
        {
            var consulta = from datos in this.context.Departamentos
                           where datos.Dept_no == dept_no
                           select datos;

            return await consulta.FirstOrDefaultAsync();
        }


        public async Task CreateDepartamentoAsync
            (int dept_no, string nombre, string Loc)
        {
            Departamento dept = new Departamento();

            dept.Dept_no = dept_no;
            dept.Dnombre = nombre;
            dept.Loc = Loc;


            await this.context.Departamentos.AddAsync(dept);

            await this.context.SaveChangesAsync();
        }

        public async Task DeleteDepartamentoAsync(int dept_no)
        {

            Departamento dept = await
                this.FindDepartamentoAsync(dept_no);

            this.context.Departamentos.Remove(dept);

            await this.context.SaveChangesAsync();
        }

        public async Task UpdateDepartamentoAsync
            (int dept_no, string nombre, string Loc)
        {


            Departamento dept = await
                this.FindDepartamentoAsync(dept_no);


            dept.Dnombre = nombre;
            dept.Loc = Loc;
            dept.Dept_no = dept_no;



            await this.context.SaveChangesAsync();
        }
    }
}
