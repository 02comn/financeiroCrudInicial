using Microsoft.AspNetCore.Mvc;
using PrjFinanceiro.Models;
using System.Linq;

namespace PrjFinanceiro.Controllers
{
    public class TipoContaController : Controller
    {
        private readonly AppDbContext _context;

        public TipoContaController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var lista = _context.TipoConta.ToList();
            ViewBag.nomesenai = "SENAI";
            
            return View(lista); // Passa a lista para a View
        }

        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(string descricao, string sigla)
        {
            // Criamos o objeto manualmente com os dados que vieram do formulário
            var novoTipoConta = new TipoConta
            {
                Descricao = descricao,
                Sigla = sigla
            };

            if (!string.IsNullOrEmpty(sigla))
            {
                _context.TipoConta.Add(novoTipoConta);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View();
        }

        // GET: TipoConta/Editar/5
        [HttpGet]
        public IActionResult Editar(int id)
        {
            // Busca a TipoConta pelo código (ID)
            var tipoConta = _context.TipoConta.FirstOrDefault(a => a.Codigo == id);

            if (tipoConta == null)
            {
                return NotFound();
            }

            return View(tipoConta); // Passa o objeto para a View preencher os campos
        }

        // POST: TipoConta/Editar
        [HttpPost]
        public IActionResult Editar(int codigo, string descricao, string sigla)
        {
            // Busca o registro existente no banco
            var tipoContaNoBanco = _context.TipoConta.FirstOrDefault(a => a.Codigo == codigo);

            if (tipoContaNoBanco != null)
            {
                // Atualiza os atributos manualmente
                tipoContaNoBanco.Codigo = codigo;
                tipoContaNoBanco.Descricao = descricao;
                tipoContaNoBanco.Sigla = sigla;

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View();
        }
        // GET: TipoConta/Excluir/5
        [HttpGet]
        public IActionResult Excluir(int id)
        {
            // Busca a TipoConta para mostrar ao usuário o que ele está prestes a apagar
            var tipoConta = _context.TipoConta.FirstOrDefault(a => a.Codigo == id);

            if (tipoConta == null)
            {
                return NotFound();
            }

            return View(tipoConta);
        }

        // POST: TipoConta/ExcluirConfirmado
        [HttpPost]
        public IActionResult ExcluirConfirmado(int codigo)
        {
            var tipoConta = _context.TipoConta.FirstOrDefault(a => a.Codigo == codigo);

            if (tipoConta != null)
            {
                _context.TipoConta.Remove(tipoConta);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }



    }
}
