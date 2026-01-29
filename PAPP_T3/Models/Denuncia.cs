using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PAPP_T3.Models
{
    public enum ReportStatus { Open, InAnalysis, Closed }
    public enum ReportOutcome { Pending, Valid, Invalid } // Procedente / Não Procedente

    public class Denuncia
    {
        public int Id { get; set; }

        // --- QUEM DENUNCIOU ---
        public string? ReporterId { get; set; }
        [ForeignKey("ReporterId")]
        public ApplicationUser? Reporter { get; set; }

        // --- O QUE FOI DENUNCIADO (Pode ser um Carro OU um Utilizador) ---
        public int? CarroId { get; set; }
        [ForeignKey("CarroId")]
        public Carro? Carro { get; set; }

        public string? TargetUserId { get; set; } // Utilizador denunciado
        [ForeignKey("TargetUserId")]
        public ApplicationUser? TargetUser { get; set; }

        // --- DETALHES ---
        [Required]
        public string Title { get; set; } // Motivo resumido

        [Required]
        public string Description { get; set; } // Descrição detalhada

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // --- GESTÃO (BACKOFFICE) ---
        public ReportStatus Status { get; set; } = ReportStatus.Open;

        public ReportOutcome Outcome { get; set; } = ReportOutcome.Pending;

        public string? AdminNotes { get; set; } // Notas do admin sobre a decisão

        public string? ProcessedById { get; set; } // Que admin tratou disto
        [ForeignKey("ProcessedById")]
        public ApplicationUser? ProcessedBy { get; set; }

        public DateTime? ClosedAt { get; set; }
    }
}