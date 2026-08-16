# Master Pulse

Plataforma automática de conteúdo para a experiência de pacientes e visitantes nas recepções da Master Health.

## O que é

O Master Pulse importa pesquisas de satisfação, calcula indicadores e seleciona comentários claramente positivos. O **Master Health Play Player** combina esse conteúdo com vídeos lifestyle, mensagens aspiracionais responsáveis, procedimentos, médicos, educação, jornadas e conteúdo institucional em uma experiência audiovisual contínua para televisão.

**Master Pulse é um nome técnico interno provisório.** Nas telas públicas aparecerá somente a marca Master Health. O nome da planilha será configurável e não ficará gravado na identidade do código.

O filtro é conservador: para ser publicado, o comentário precisa ter notas suficientes, elogio explícito e nenhum sinal de crítica, conteúdo misto, linguagem ofensiva ou dado pessoal. Quando existe dúvida, o conteúdo é bloqueado. Não existe aprovação manual individual.

## Objetivos

- importar Excel no desenvolvimento e Google Sheets na produção;
- ignorar linhas inválidas e respostas duplicadas;
- calcular indicadores com todas as respostas válidas;
- publicar somente comentários seguros e positivos;
- organizar diferentes fontes em um modelo interno extensível de conteúdo;
- exigir aprovação explícita antes de qualquer item entrar na playlist pública;
- exibir o nome consentido da paciente somente em depoimentos publicados;
- nunca enviar CPF ou número de documento para as telas;
- identificar o profissional responsável nos depoimentos autorizados;
- operar principalmente em equipamento conectado por HDMI, com atualização automática futura;
- manter a exibição Offline por pendrive como contingência.

## Produtos

- **Master Pulse:** pesquisa, indicadores e classificação dos comentários.
- **[Master Health Play Player](displays/MasterHealth.Play.Player/README.md):** produto principal conectado, com motor de conteúdo, playlist Full HD e evolução para sincronização e cache.
- **[Master Health Play Offline](displays/MasterHealth.Play.Offline/README.md):** mídia Full HD por pendrive preservada como contingência.

## Fluxo

```text
Pesquisas                 Conteúdo editorial autorizado
    ↓                                  ↓
validação, classificação e normalização por fonte
                       ↓
       catálogo interno de conteúdo público
                       ↓
            playlist do Play Player
                       ↓
       computador/mini-PC → HDMI → TV
```

## Solução

- `MasterPulse.Domain`: entidades e contratos de negócio.
- `MasterPulse.Application`: classificação, hash e casos de uso.
- `MasterPulse.Application/Play`: catálogo, validação, fontes e adaptação para o Player.
- `MasterPulse.Infrastructure`: Excel, EF Core, SQLite e migrations.
- `MasterPulse.Tests`: testes unitários, persistência e integração.
- `displays/MasterHealth.Play.Player`: servidor ASP.NET Core e experiência conectada em HTML, CSS e JavaScript.
- `displays/MasterHealth.Play.Offline`: gerador de mídia estática para contingência.

Projetos futuros poderão separar a API central quando implantação e administração exigirem. A V1 mantém servidor e interface juntos para evitar complexidade prematura.

## Estado atual

Concluído:

1. normalização e classificação conservadora;
2. importação do Excel;
3. hash SHA-256 e deduplicação;
4. Entity Framework Core, SQLite e migration;
5. validação ponta a ponta do Excel até o banco;
6. indicadores e `DashboardSnapshot`, incluindo evolução mensal e comentários publicados recentes.

Também concluídos: identidade visual e Gerador Offline, incluindo carrossel contínuo de avaliações; fundação do Player conectado com catálogo extensível, nove tipos de conteúdo, aprovação pública, agenda, endpoint de playlist e sequência audiovisual Full HD. A V1 de `LifestyleVideo` possui três variantes, três WebM abstratos gerados localmente e controle para manter somente o vídeo ativo reproduzindo.

Próxima etapa: ligar o Player ao `DashboardSnapshotService` e ao Google Sheets, persistir o conteúdo editorial e então implementar sincronização com cache. O Atualizador USB foi repriorizado como contingência.

Consulte o [roadmap completo](docs/ROADMAP.md), a [arquitetura](docs/ARCHITECTURE.md), as [decisões](docs/decisions/) e a [política de documentação](docs/DOCUMENTATION.md).

## Privacidade

- CPF e outros documentos são usados somente de forma transitória e não possuem coluna no SQLite;
- o nome consentido da paciente é persistido como `PatientDisplayName` somente para depoimentos publicados;
- o nome do profissional pode aparecer no mesmo cartão;
- comentários bloqueados têm seu texto e o nome de exibição da paciente descartados;
- todo item editorial exige aprovação explícita para exibição pública;
- fotos, vídeos e resultados só poderão vir de fonte autorizada, sem raspagem de sistemas corporativos;
- logs e diagnósticos não devem conter conteúdo completo ou dados pessoais;
- planilhas, bancos e credenciais não podem entrar no GitHub.

## Tecnologias

C#, .NET 10, ASP.NET Core, Entity Framework Core, SQLite, ClosedXML, SkiaSharp, HTML, CSS, JavaScript e xUnit. SignalR será adicionado quando a sincronização básica estiver estável.

## Executar os testes

```sh
dotnet test MasterPulse.slnx
```

Documentação é parte da definição de pronto e deve ser atualizada no mesmo commit de qualquer mudança relevante.
