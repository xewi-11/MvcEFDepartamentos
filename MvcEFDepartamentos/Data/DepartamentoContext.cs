using Microsoft.EntityFrameworkCore;
using MvcEFDepartamentos.Models;

namespace MvcEFDepartamentos.Data
{
    public class DepartamentoContext : DbContext
    {

        public DepartamentoContext(DbContextOptions<DepartamentoContext> options) : base(options) { }

        public DbSet<Departamento> Departamentos { get; set; } = null!;
    }
}
