namespace PesquisaApp.Api.Dtos
{
    public static class OpcaoDto
    {
        public sealed class OpcaoRequest
        {
            public string Texto { get; set; } = string.Empty;
        }

        public sealed class OpcaoResponse
        {
            public string Texto { get; set; } = string.Empty;
        }
    }
}
