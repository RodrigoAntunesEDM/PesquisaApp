namespace PesquisaApp.Api.Dtos
{
    public static class RespostaDto
    {
        public sealed class RespostaRequest
        {
            public string ChaveRespondente { get; set; } = default!;
            public string Canal { get; set; } = string.Empty;
            public List<RespostaQuestaoDto.RespostaQuestaoRequest> RespostasQuestoes { get; set; } = new();
        }

        public sealed class RespostaResponse
        {
            public string ChaveRespondente { get; set; } = default!;
            public string Canal { get; set; } = string.Empty;
            public List<RespostaQuestaoDto.RespostaQuestaoResponse> RespostasQuestoes { get; set; } = new();
        }

    }
}
