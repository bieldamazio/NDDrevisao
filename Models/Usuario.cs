using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace NDD.Models
{
    public abstract class Usuario
    {
        [Key] public int Id { get; set; }
        [Required] public string Nome { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        [Required, DataType(DataType.Password)] public virtual string Senha { get; set; }
    }

    public class Cliente : Usuario
    {
        [Required, DataType(DataType.Date), Display(Name = "Data de Nascimento")] public DateTime DataNascimento { get; set; }
        [Required(ErrorMessage = "Por favor selecione um dos planos")] [Display(Name = "Plano de Pagamento")] public string PlanoPagamento { get; set; }
    }

    public class Gestor : Usuario
    {
        public string Empresa { get; set; }
        [Display(Name = "Cargo")] public string Cargo { get; set; }
    }
}