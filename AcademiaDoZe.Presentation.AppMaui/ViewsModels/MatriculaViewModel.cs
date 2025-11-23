// Erica Cristina Silva Chagas
using AcademiaDoZe.Application.DTOs;
using AcademiaDoZe.Application.Enums;
using AcademiaDoZe.Application.Interfaces;
using CommunityToolkit.Mvvm.Input;

namespace AcademiaDoZe.Presentation.AppMaui.ViewModels
{
    [QueryProperty(nameof(MatriculaId), "Id")]
    public partial class MatriculaViewModel : BaseViewModel
    {
        // 🔵 Lista carregada do banco para o Picker
        public IEnumerable<PlanoDTO> PlanosDisponiveis { get; private set; } = [];

        // 🔵 ENUM fixo de restrições médicas
        // Usado apenas para listagem, mas não para o Checkbox Binding (que usa as propriedades Has...)
        public IEnumerable<EAppMatriculaRestricoes> MatriculaRestricoes { get; } =
            Enum.GetValues(typeof(EAppMatriculaRestricoes)).Cast<EAppMatriculaRestricoes>();

        private readonly IMatriculaService _matriculaService;
        private readonly IAlunoService _alunoService;
        private readonly IPlanoService _planoService;

        // ----------------------------------------------------------
        // ✔ Propriedades Base e Matrícula
        // ----------------------------------------------------------
        private MatriculaDTO _matricula = new()
        {
            Id = 0,
            AlunoMatricula = new AlunoDTO()
            {
                Nome = "",
                Cpf = "",
                DataNascimento = DateOnly.MinValue,
                Telefone = "",
                Endereco = new LogradouroDTO()
                {
                    Cep = "",
                    Nome = "",
                    Bairro = "",
                    Cidade = "",
                    Estado = "",
                    Pais = ""
                },
                Numero = "",
                Complemento = "",
                Senha = "",
                Foto = new ArquivoDTO()
            },
            Plano = new PlanoDTO()
            {
                Tipo = "",
                Descricao = "",
                Preco = 0,
                DuracaoEmDias = 30,
                Ativo = true
            },
            DataInicio = DateOnly.FromDateTime(DateTime.Today),
            DataFim = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
            Objetivo = "",
            RestricoesMedicas = EAppMatriculaRestricoes.None,
            ObservacoesRestricoes = "",
            LaudoMedico = new ArquivoDTO()
        };

        public MatriculaDTO Matricula
        {
            get => _matricula;
            set => SetProperty(ref _matricula, value);
        }

        // ID da matrícula que vem da URL
        private int _matriculaId;
        public int MatriculaId
        {
            get => _matriculaId;
            set => SetProperty(ref _matriculaId, value);
        }

        private bool _isEditMode;
        public bool IsEditMode
        {
            get => _isEditMode;
            set => SetProperty(ref _isEditMode, value);
        }

        // ----------------------------------------------------------
        // 🟢 ADICIONADO: Propriedades para Checkboxes de Restrições (Binding do XAML)
        // ----------------------------------------------------------
        private bool _hasDiabetes;
        public bool HasDiabetes
        {
            get => _hasDiabetes;
            set => SetProperty(ref _hasDiabetes, value);
        }

        private bool _hasPressaoAlta;
        public bool HasPressaoAlta
        {
            get => _hasPressaoAlta;
            set => SetProperty(ref _hasPressaoAlta, value);
        }

        private bool _hasLabirintite;
        public bool HasLabirintite
        {
            get => _hasLabirintite;
            set => SetProperty(ref _hasLabirintite, value);
        }

        private bool _hasAlergias;
        public bool HasAlergias
        {
            get => _hasAlergias;
            set => SetProperty(ref _hasAlergias, value);
        }

        private bool _hasProblemasRespiratorios;
        public bool HasProblemasRespiratorios
        {
            get => _hasProblemasRespiratorios;
            set => SetProperty(ref _hasProblemasRespiratorios, value);
        }

        private bool _hasRemedioContinuo;
        public bool HasRemedioContinuo
        {
            get => _hasRemedioContinuo;
            set => SetProperty(ref _hasRemedioContinuo, value);
        }

        // ----------------------------------------------------------
        // ✔ Construtor
        // ----------------------------------------------------------
        public MatriculaViewModel(
            IMatriculaService matriculaService,
            IAlunoService alunoService,
            IPlanoService planoService)
        {
            _matriculaService = matriculaService;
            _alunoService = alunoService;
            _planoService = planoService;

            Title = "Detalhes da Matrícula";
        }

        // ----------------------------------------------------------
        // ✔ Inicialização da tela
        // ----------------------------------------------------------
        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true;

                // 🔵 CARREGA PLANOS DO BANCO
                PlanosDisponiveis = await _planoService.ObterTodosAsync();
                OnPropertyChanged(nameof(PlanosDisponiveis));

                // Se é nova matrícula, define o primeiro plano automaticamente
                if (PlanosDisponiveis.Any())
                {
                    if (Matricula.Plano == null || Matricula.Plano.Id == 0)
                    {
                        Matricula.Plano = PlanosDisponiveis.First();
                        AtualizarDataFim();
                        OnPropertyChanged(nameof(Matricula));
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlert(
                        "Aviso",
                        "Nenhum plano cadastrado.",
                        "OK");
                }

                // Modo edição
                if (MatriculaId > 0)
                {
                    IsEditMode = true;
                    Title = "Editar Matrícula";
                    await LoadMatriculaAsync();
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ----------------------------------------------------------
        // ✔ Buscar aluno por CPF
        // ----------------------------------------------------------
        [RelayCommand]
        public async Task SearchByCpfAsync()
        {
            if (string.IsNullOrWhiteSpace(Matricula.AlunoMatricula.Cpf))
                return;

            try
            {
                IsBusy = true;

                var cpfNormalized = new string(Matricula.AlunoMatricula.Cpf.Where(char.IsDigit).ToArray());
                var aluno = await _alunoService.ObterPorCpfAsync(cpfNormalized);

                if (aluno == null)
                {
                    await Shell.Current.DisplayAlert("Aviso", "CPF não encontrado.", "OK");
                    return;
                }

                Matricula.AlunoMatricula = aluno;
                OnPropertyChanged(nameof(Matricula));
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ----------------------------------------------------------
        // ✔ Carregar matrícula para edição
        // ----------------------------------------------------------
        [RelayCommand]
        public async Task LoadMatriculaAsync()
        {
            if (MatriculaId <= 0)
                return;

            try
            {
                IsBusy = true;
                var data = await _matriculaService.ObterPorIdAsync(MatriculaId);

                if (data != null)
                {
                    Matricula = data;
                    AtualizarDataFim();

                    // 🟢 ADICIONADO: Preenche os Checkboxes ao carregar a matrícula
                    CarregarRestricoes(data.RestricoesMedicas);

                    OnPropertyChanged(nameof(Matricula));
                    OnPropertyChanged(nameof(PlanosDisponiveis));
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ----------------------------------------------------------
        // ✔ Salvar matrícula
        // ----------------------------------------------------------
        [RelayCommand]
        public async Task SaveMatriculaAsync()
        {
            if (IsBusy)
                return;

            // 🟢 ADICIONADO: Combina os Checkboxes no Enum ANTES de validar/salvar
            Matricula.RestricoesMedicas = GerarRestricoesEnum();

            if (!ValidateMatricula(Matricula))
                return;

            try
            {
                IsBusy = true;

                if (IsEditMode)
                    await _matriculaService.AtualizarAsync(Matricula);
                else
                    await _matriculaService.AdicionarAsync(Matricula);

                await Shell.Current.DisplayAlert(
                    "Sucesso",
                    IsEditMode ? "Matrícula atualizada!" : "Matrícula criada!",
                    "OK");

                await Shell.Current.GoToAsync("..");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ----------------------------------------------------------
        // ✔ Cálculo de datas baseado no plano escolhido
        // ----------------------------------------------------------
        public DateOnly DataInicio
        {
            get => Matricula.DataInicio;
            set
            {
                Matricula.DataInicio = value;
                AtualizarDataFim();
                OnPropertyChanged(nameof(DataInicio));
                OnPropertyChanged(nameof(DataFim));
            }
        }

        public DateOnly DataFim
        {
            get => Matricula.DataFim;
            set
            {
                Matricula.DataFim = value;
                OnPropertyChanged(nameof(DataFim));
            }
        }

        private void AtualizarDataFim()
        {
            if (Matricula.Plano != null)
            {
                Matricula.DataFim = Matricula.DataInicio.AddDays(Matricula.Plano.DuracaoEmDias);
                OnPropertyChanged(nameof(DataFim));
            }
        }

        // ----------------------------------------------------------
        // 🟢 ADICIONADO: Métodos de Conversão de Restrições (Enum Flags)
        // ----------------------------------------------------------

        /// <summary>
        /// Combina as propriedades booleanas individuais (Checkboxes) em um único valor Enum para salvar.
        /// </summary>
        private EAppMatriculaRestricoes GerarRestricoesEnum()
        {
            EAppMatriculaRestricoes restricoes = EAppMatriculaRestricoes.None;

            // Usa o operador OR bit a bit (|) para combinar os valores
            if (HasDiabetes)
                restricoes |= EAppMatriculaRestricoes.Diabetes;
            if (HasPressaoAlta)
                restricoes |= EAppMatriculaRestricoes.PressaoAlta;
            if (HasLabirintite)
                restricoes |= EAppMatriculaRestricoes.Labirintite;
            if (HasAlergias)
                restricoes |= EAppMatriculaRestricoes.Alergias;
            if (HasProblemasRespiratorios)
                restricoes |= EAppMatriculaRestricoes.ProblemasRespiratorios;
            if (HasRemedioContinuo)
                restricoes |= EAppMatriculaRestricoes.RemedioContinuo;

            return restricoes;
        }

        /// <summary>
        /// Converte o Enum de volta para as propriedades booleanas (Checkboxes) para edição.
        /// </summary>
        private void CarregarRestricoes(EAppMatriculaRestricoes restricoes)
        {
            HasDiabetes = restricoes.HasFlag(EAppMatriculaRestricoes.Diabetes);
            HasPressaoAlta = restricoes.HasFlag(EAppMatriculaRestricoes.PressaoAlta);
            HasLabirintite = restricoes.HasFlag(EAppMatriculaRestricoes.Labirintite);
            HasAlergias = restricoes.HasFlag(EAppMatriculaRestricoes.Alergias);
            HasProblemasRespiratorios = restricoes.HasFlag(EAppMatriculaRestricoes.ProblemasRespiratorios);
            HasRemedioContinuo = restricoes.HasFlag(EAppMatriculaRestricoes.RemedioContinuo);
        }

        // ----------------------------------------------------------
        // ✔ Validação
        // ----------------------------------------------------------
        private static bool ValidateMatricula(MatriculaDTO m)
        {
            if (string.IsNullOrWhiteSpace(m.AlunoMatricula?.Cpf))
            {
                Shell.Current.DisplayAlert("Validação", "CPF é obrigatório.", "OK");
                return false;
            }

            if (string.IsNullOrWhiteSpace(m.Objetivo))
            {
                Shell.Current.DisplayAlert("Validação", "Objetivo é obrigatório.", "OK");
                return false;
            }

            return true;
        }

        // ----------------------------------------------------------
        // ✔ Selecionar foto do laudo médico
        // ----------------------------------------------------------
        [RelayCommand]
        public async Task SelecionarFotoAsync()
        {
            try
            {
                string escolha = await Shell.Current.DisplayActionSheet(
                    "Selecionar imagem",
                    "Cancelar", null,
                    "Galeria", "Câmera");

                FileResult? result = null;

                if (escolha == "Galeria")
                {
                    result = await FilePicker.Default.PickAsync(new PickOptions
                    {
                        PickerTitle = "Selecione uma imagem",
                        FileTypes = FilePickerFileType.Images
                    });
                }
                else if (escolha == "Câmera")
                {
                    if (!MediaPicker.Default.IsCaptureSupported)
                    {
                        await Shell.Current.DisplayAlert("Erro", "Câmera não suportada.", "OK");
                        return;
                    }

                    result = await MediaPicker.Default.CapturePhotoAsync();
                }

                if (result != null)
                {
                    using var stream = await result.OpenReadAsync();
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);

                    // Garante que o DTO existe
                    Matricula.LaudoMedico ??= new ArquivoDTO();

                    // Salva bytes no DTO
                    Matricula.LaudoMedico.Conteudo = ms.ToArray();

                    // Atualiza a tela
                    OnPropertyChanged(nameof(Matricula));
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Erro", ex.Message, "OK");
            }
        }
    }
}