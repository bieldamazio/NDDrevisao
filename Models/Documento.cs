using System;
using System.ComponentModel.DataAnnotations;

namespace NDD.Models
{
    public abstract class Documento
    {
        [Key] public int Id { get; set; }

        [Required] public string NomeArquivo { get; set; }
        [Required] public string Path { get; set; }
        [Required] public DateTime DataCriacao { get; set; }
        [Required] public string TipoDocumento { get; set; }
        [Required] public string Responsavel { get; set; }
    }

    public class DocumentoTemporario : Documento
    {
        [Required][Display(Name = "Tempo de Armazenamento (meses)")] public int TempoArmazenamentoMeses { get; set; }
    }

    public class DocumentoDefinitivo : Documento
    {
        [Required][Display(Name = "Tipo de Arquivo")] public string TipoArquivo { get; set; }
    }
}
