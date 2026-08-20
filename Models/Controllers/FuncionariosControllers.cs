using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProjetoRH.Models.Enuns; // os atibutios api, route e controllerbase precisam desse framework para funcionar.

namespace ProjetoRH.Models.Controllers
{
    [ApiController] //é uma api de requisição http
    [Route("[controller]")] // é usado para definir a rota a ser digitada no navegador para chamar a controller e o metodo
    public class FuncionariosControllers : ControllerBase // toda classe herdara o controllerBase
    {
        private static List<Funcionarios> lista = new List<Funcionarios>()
        {
            //Modo de criação e inclusão de objetos de uma só vez
            new Funcionarios() { Id = 1, Nome = "Neymar", Cpf = "12345678910", DataAdmissao = DateTime.Parse("01/01/2000"), Salario = 100.000M, TipoFuncionario = TipoFuncionarioEnum.CLT },
            new Funcionarios() { Id = 2, Nome = "Cristiano Ronaldo", Cpf = "01987654321", DataAdmissao = DateTime.Parse("30/06/2002"), Salario = 150.000M, TipoFuncionario = TipoFuncionarioEnum.CLT },
            new Funcionarios() { Id = 3, Nome = "Messi", Cpf = "135792468", DataAdmissao = DateTime.Parse("01/11/2003"), Salario = 70.000M, TipoFuncionario = TipoFuncionarioEnum.Aprendiz },
            new Funcionarios() { Id = 4, Nome = "Mbappe", Cpf = "246813579", DataAdmissao = DateTime.Parse("15/09/2005"), Salario = 80.000M, TipoFuncionario = TipoFuncionarioEnum.Aprendiz },
            new Funcionarios() { Id = 5, Nome = "Lewa", Cpf = "246813579", DataAdmissao = DateTime.Parse("20/10/1998"), Salario = 90.000M, TipoFuncionario = TipoFuncionarioEnum.Aprendiz },
            new Funcionarios() { Id = 6, Nome = "Rodrigo Garro", Cpf = "246813579", DataAdmissao = DateTime.Parse("13/12/1997"), Salario = 300.000M, TipoFuncionario = TipoFuncionarioEnum.CLT }
        };

        // proximo codigo Aqui
[HttpGet("GetFirst")]
        public IActionResult GetFirst()
        {
         Funcionarios f = lista[0];
         return Ok(f);

        }
[HttpGet("GetAll")]
 public IActionResult Get()
        {
            return Ok(lista);
        }

        [HttpPost]
        public IActionResult AddFuncionario(Funcionarios novoFuncionario)
        {
            lista.Add(novoFuncionario);
            return Ok(lista);
        }
















































































    }
}