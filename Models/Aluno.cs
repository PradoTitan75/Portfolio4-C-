using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioComercial.Models
{
    [Table("alunos")]
    public class Aluno
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("idade")]
        public int Idade { get; set; }

        [Column("nota")]
        public double Nota { get; set; }

        // Propriedade auxiliar para exibição
        public string SituacaoFormatada =>
            Nota >= 7.0 ? "✅ Aprovado" : "❌ Reprovado";

        public override string ToString() =>
            $"{Nome} | Idade: {Idade} | Nota: {Nota:F1} | {SituacaoFormatada}";
    }
}
