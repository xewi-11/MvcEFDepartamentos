using Microsoft.AspNetCore.Mvc;
using MvcEFDepartamentos.Models;
using MvcEFDepartamentos.Repositories;

namespace MvcEFDepartamentos.Controllers
{
    public class DepartamentosController : Controller
    {
        private RepositoryDepartamento repo;

        public DepartamentosController(RepositoryDepartamento repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            return View(departamentos);
        }
        public async Task<IActionResult> Details(int dept_no)
        {
            Departamento dept =
               await this.repo.FindDepartamentoAsync(dept_no);
            return View(dept);
        }

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Departamento dept)
        {
            await this.repo.CreateDepartamentoAsync(dept.Dept_no,
                dept.Dnombre, dept.Loc);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int dept_no)
        {
            await this.repo.DeleteDepartamentoAsync(dept_no);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int dept_no)
        {
            Departamento departamento =
                await this.repo.FindDepartamentoAsync(dept_no);
            return View(departamento);
        }


        [HttpPost]
        public async Task<IActionResult> Update(Departamento departamento)
        {
            await this.repo.UpdateDepartamentoAsync(departamento.Dept_no,
                departamento.Dnombre, departamento.Loc);

            return RedirectToAction("Index");
        }
    }
}
