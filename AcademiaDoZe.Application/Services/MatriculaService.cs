//Erica Cristina Silva Chagas

using AcademiaDoZe.Application.DTOs;
using AcademiaDoZe.Application.Interfaces;
using AcademiaDoZe.Application.Mappings;
using AcademiaDoZe.Domain.Entities;
using AcademiaDoZe.Domain.Repositories;

namespace AcademiaDoZe.Application.Services
{
    internal class MatriculaService : IMatriculaService
    {
        private readonly Func<IMatriculaRepository> _repoFactory;

        public MatriculaService(Func<IMatriculaRepository> repoFactory)
        {
            _repoFactory = repoFactory ?? throw new ArgumentNullException(nameof(repoFactory));
        }

        public async Task<MatriculaDTO> AdicionarAsync(MatriculaDTO matriculaDto)
        {
            // Define a data de início como hoje
            matriculaDto.DataInicio = DateOnly.FromDateTime(DateTime.Today);

            // Calcula automaticamente a data de fim baseado no plano selecionado
            if (matriculaDto.Plano != null)
                matriculaDto.DataFim = matriculaDto.DataInicio.AddDays(matriculaDto.Plano.DuracaoEmDias);

            // Converte o DTO atualizado para entidade
            var matricula = matriculaDto.ToEntity();

            // Salva no repositório
            await _repoFactory().Adicionar(matricula);

            return matricula.ToDto();
        }

      public async Task<MatriculaDTO> AtualizarAsync(MatriculaDTO matriculaDto)
{
    var matriculaExistente = await _repoFactory().ObterPorId(matriculaDto.Id)
        ?? throw new KeyNotFoundException($"Matricula ID {matriculaDto.Id} não encontrado.");

    var matriculaAtualizada = matriculaExistente.UpdateFromDto(matriculaDto);

    // Recalcula DataFim caso o plano tenha mudado
    if (matriculaAtualizada.Plano != null)
    {
        var novaDataFim = matriculaAtualizada.DataInicio.AddDays(matriculaAtualizada.Plano.DuracaoEmDias);
        matriculaAtualizada.AtualizarDataFim(novaDataFim);
    }

    await _repoFactory().Atualizar(matriculaAtualizada);
    return matriculaAtualizada.ToDto();
}


        public async Task<IEnumerable<MatriculaDTO>> ObterAtivasAsync(int alunoId = 0)
        {
            var matriculas = await _repoFactory().ObterAtivas();
            return matriculas.Select(m => m.ToDto());
        }

        public async Task<MatriculaDTO> ObterPorAlunoIdAsync(int alunoId)
        {
            var matricula = await _repoFactory().ObterPorId(alunoId);
            return matricula.ToDto();
        }

        public async Task<MatriculaDTO> ObterPorIdAsync(int id)
        {
            var matricula = await _repoFactory().ObterPorId(id);
            return matricula?.ToDto() ?? null!;
        }

        public async Task<IEnumerable<MatriculaDTO>> ObterTodasAsync()
        {
            var matriculas = await _repoFactory().ObterTodos();
            return matriculas.Select(m => m.ToDto());
        }

        public async Task<IEnumerable<MatriculaDTO>> ObterVencendoEmDiasAsync(int dias)
        {
            var matriculas = await _repoFactory().ObterVencendoEmDias(dias);
            return matriculas.Select(m => m.ToDto());
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var matricula = await _repoFactory().ObterPorId(id);
            if (matricula == null)
                return false;

            await _repoFactory().Remover(id);
            return true;
        }
    }
}
