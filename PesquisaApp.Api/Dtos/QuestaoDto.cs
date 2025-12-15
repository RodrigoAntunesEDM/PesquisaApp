namespace PesquisaApp.Api.Dtos
{
    public static class QuestaoDto
    {
        public sealed class QuestaoRequest
        {
            public string Texto { get; set; } = string.Empty;
            public List<string> Opcoes { get; set; } = new();
        }

        public sealed class QuestaoResponse
        {
            public string Texto { get; set; } = string.Empty;
            public List<string> Opcoes { get; set; } = new();
        }
    }
}
