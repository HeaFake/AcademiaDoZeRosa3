//Erica Cristina Silva Chagas
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AcademiaDoZe.Application.Enums;
namespace AcademiaDoZe.Application.DTOs
{
    public class MatriculaDTO
    {
        public int Id { get; set; }
        public required AlunoDTO AlunoMatricula { get; set; }
        public required PlanoDTO Plano { get; set; }
        public required DateOnly DataInicio { get; set; }
        public required DateOnly DataFim { get; set; }
        public required string Objetivo { get; set; }
        public required EAppMatriculaRestricoes RestricoesMedicas { get; set; }
        public string RestricoesDescricao => RestricoesMedicas == EAppMatriculaRestricoes.None
            ? "Nenhuma restrição"
            : string.Join(", ", Enum.GetValues<EAppMatriculaRestricoes>()
                                   .Where(f => f != EAppMatriculaRestricoes.None && RestricoesMedicas.HasFlag(f)));
        public string? ObservacoesRestricoes { get; set; }
        public ArquivoDTO? LaudoMedico { get; set; }
    }
}
