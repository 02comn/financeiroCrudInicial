using System.ComponentModel.DataAnnotations;

namespace PrjFinanceiro.Models
{
    public class TipoConta
    {
        [Key]
        public int Codigo { get; set; }
        public string Descricao { get; set; }
        public string Sigla { get; set; }
    }
}
