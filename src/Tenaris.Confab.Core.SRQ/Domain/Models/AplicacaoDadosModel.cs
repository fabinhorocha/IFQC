using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tenaris.Confab.Core.SRQ.Domain.Models
{
    public class AplicacaoDadosModel
    {

        public string p_obra { get; set; }
        public string p_linha { get; set; }
        public string p_entre { get; set; }
        public float? p_comprimento_nom { get; set; }
        public double? p_diametro { get; set; }
        public string p_unid_diametro { get; set; }
        public double? p_espessura { get; set; }
        public string p_unid_espessura { get; set; }
        public string p_norma { get; set; }
        public string p_grau { get; set;}
        public string p_cliente { get; set; }
        public string p_patio { get; set; }
        public int? p_quadra { get; set; }
        public int? p_lote { get; set; }
        public string p_corrida { get; set; }
        public long? p_total_pedido { get; set; }
        public decimal? p_total_peso { get; set; }
        public decimal? p_total_comprimento { get; set; }
        public decimal? p_total_pecas { get; set; }
        public double? p_peso_teorico { get; set; }
        public float? p_tol_max_comprimento { get; set; }

    }
}
