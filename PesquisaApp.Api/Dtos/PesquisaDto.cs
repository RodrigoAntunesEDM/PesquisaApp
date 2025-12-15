namespace PesquisaApp.Api.Dtos
{
    public static class PesquisaDto
    {
        public sealed class PesquisaRequest
        {
            public string Titulo { get; set; } = string.Empty;
        }

        public sealed class PesquisaResponse
        {
            public Guid Id { get; set; }
            public string Titulo { get; set; } = string.Empty;
            public DateTime DataCriacao { get; set; }
            public DateTime DataAlteracao { get; set; }
            public bool Ativa { get; set; }
        }
    }
}
