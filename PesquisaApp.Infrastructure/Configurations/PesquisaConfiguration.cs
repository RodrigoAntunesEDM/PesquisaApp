using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PesquisaApp.Domain.Entities;

public sealed class PesquisaConfiguration
    : IEntityTypeConfiguration<Pesquisa>
{
    public void Configure(EntityTypeBuilder<Pesquisa> builder)
    {
        builder.ToTable("Pesquisas");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Titulo)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Ativa)
            .IsRequired();

        builder.Property(p => p.DataCriacao)
            .IsRequired();

        builder.Property(p => p.DataAlteracao);

        builder.Metadata
            .FindNavigation(nameof(Pesquisa.Respostas))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        // =========================
        // QUESTÕES (Value Object)
        // =========================
        builder.OwnsMany(p => p.Questoes, q =>
        {
            q.ToTable("Questoes");
            q.WithOwner().HasForeignKey("PesquisaId");

            q.Property<Guid>("Id");
            q.HasKey("Id");

            q.Property(x => x.Texto)
                .IsRequired()
                .HasMaxLength(500);

            // =========================
            // OPÇÕES (Value Object)
            // =========================
            q.OwnsMany(x => x.Opcoes, o =>
            {
                o.ToTable("Opcoes");
                o.WithOwner().HasForeignKey("QuestaoId");

                o.Property<Guid>("Id");
                o.HasKey("Id");

                o.Property(x => x.Texto)
                    .IsRequired()
                    .HasMaxLength(200);
            });
        });

        // =========================
        // RESPOSTAS (Value Object)
        // =========================
        builder.OwnsMany(p => p.Respostas, r =>
        {
            r.ToTable("Respostas");
            r.WithOwner().HasForeignKey("PesquisaId");

            r.Property<Guid>("Id");
            r.HasKey("Id");

            r.Property<string>("_canal")
                .HasColumnName("Canal")
                .IsRequired()
                 .HasMaxLength(100);

            r.Property<string>("_chaveRespondente")
                .HasColumnName("ChaveRespondente")
                .IsRequired()
                .HasMaxLength(150);

            //r.HasIndex("PesquisaId", "ChaveRespondente").IsUnique();

            r.OwnsMany(x => x.RespostasQuestoes, rq =>
            {
                rq.ToTable("RespostasQuestoes");
                rq.WithOwner().HasForeignKey("RespostaId");

                rq.Property<Guid>("Id");
                rq.HasKey("Id");
            });

            //Aqui
            r.Navigation(x => x.RespostasQuestoes)
                 .HasField("_respostas")
                 .UsePropertyAccessMode(PropertyAccessMode.Field);

        });
    }
}
