using System;

namespace CalculadoraJuros
{
    // 1. DTO (Data Transfer Object)
    // Serve apenas para transportar os dados do cálculo de forma organizada
    public class DetalheCalculo
    {
        public decimal ValorOriginal { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataCalculo { get; set; }
        public int DiasAtraso { get; set; }
        public decimal ValorJuros { get; set; }
        public decimal ValorTotal => ValorOriginal + ValorJuros;
    }

    // 2. LÓGICA DE NEGÓCIO
    public class CalculadoraMulta
    {
        // Taxa definida no requisito: 2,5% ao dia
        private const decimal TaxaDiaria = 0.025m;

        public DetalheCalculo Processar(decimal valor, DateTime vencimento)
        {
            var hoje = DateTime.Now.Date; // Ignora a hora, considera apenas a data
            var diasAtraso = (hoje - vencimento.Date).Days;

            // Regra de negócio: Se não venceu, não tem juros
            if (diasAtraso <= 0)
            {
                return new DetalheCalculo
                {
                    ValorOriginal = valor,
                    DataVencimento = vencimento,
                    DataCalculo = hoje,
                    DiasAtraso = 0,
                    ValorJuros = 0
                };
            }

            // Cálculo: Valor * (0.025 * Dias)
            decimal totalJuros = valor * (TaxaDiaria * diasAtraso);

            return new DetalheCalculo
            {
                ValorOriginal = valor,
                DataVencimento = vencimento,
                DataCalculo = hoje,
                DiasAtraso = diasAtraso,
                ValorJuros = totalJuros
            };
        }
    }
}