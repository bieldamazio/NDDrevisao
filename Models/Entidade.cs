using System.ComponentModel.DataAnnotations;

namespace NDD.Models
{
    public abstract class Entidade
    {
        [Key]
        public int Id { get; set; }

        [Required] [Display(Name = "Razão Social")]
        public string RazaoSocial { get; set; }

        [Required] [StringLength(14)] [Display(Name = "CNPJ")]
        public string Cnpj { get; set; }
    }

    public class Empresa : Entidade
    {
        [Required] [Display(Name = "ISS")]
        public decimal Iss { get; set; }

        [Required] [Display(Name = "Ramo de Atuação")]
        public string RamoAtuacao { get; set; }
    }

    public class TerceiroSetor : Entidade
    {
        [Required] [Display(Name = "Nome da Entidade Social")]
        public string NomeEntidadeSocial { get; set; }
    }
}