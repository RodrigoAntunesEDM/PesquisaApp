namespace PesquisaApp.Api.Dtos
{
    public static class RespostaQuestaoDto
    {
        public sealed class RespostaQuestaoRequest
        {
            public string QuestaoTexto { get; set; } = string.Empty;
            public string OpcaoTexto { get; set; } = string.Empty;
        }

        public sealed class RespostaQuestaoResponse
        {
            public string QuestaoTexto { get; set; } = string.Empty;
            public string OpcaoTexto { get; set; } = string.Empty;
        }


        public sealed class RemoverRespostaQuestao
        {
            public string ChaveRespondente { get; set; } = default!;
            public string QuestaoTexto { get; set; } = default!;
        }
    }
}
