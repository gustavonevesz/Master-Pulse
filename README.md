# Master Pulse

Sistema de experiência do paciente da Master Health e primeiro módulo do **Master Health Play**.

## O que é

O Master Pulse importa pesquisas de satisfação, calcula indicadores e seleciona automaticamente comentários claramente positivos para exibição nas televisões da empresa.

**Master Pulse é um nome técnico interno provisório.** Nas telas públicas aparecerá somente a marca Master Health. O nome da planilha será configurável e não ficará gravado na identidade do código.

O filtro é conservador: para ser publicado, o comentário precisa ter notas suficientes, elogio explícito e nenhum sinal de crítica, conteúdo misto, linguagem ofensiva ou dado pessoal. Quando existe dúvida, o conteúdo é bloqueado. Não existe aprovação manual individual.

## Objetivos

- importar Excel no desenvolvimento e Google Sheets na produção;
- ignorar linhas inválidas e respostas duplicadas;
- calcular indicadores com todas as respostas válidas;
- publicar somente comentários seguros e positivos;
- exibir o nome consentido da paciente somente em depoimentos publicados;
- nunca enviar CPF ou número de documento para as telas;
- identificar o profissional responsável nos depoimentos autorizados;
- oferecer exibição Offline por pendrive;
- evoluir para uma plataforma conectada em equipamentos HDMI.

## Produtos

- **Master Pulse:** pesquisa, indicadores e classificação dos comentários.
- **[Master Health Play Offline](displays/MasterHealth.Play.Offline/README.md):** primeira entrega, com mídia Full HD e um atualizador Windows que reconhece e verifica o pendrive preparado.
- **[Master Health Play Player](displays/MasterHealth.Play.Player/README.md):** evolução conectada, com playlists, atualização automática e cache.

## Fluxo

```text
Excel local ou Google Sheets
            ↓
Validação e classificação
            ↓
SHA-256 e deduplicação
            ↓
SQLite
            ↓
Indicadores e conteúdo autorizado
            ↓
Play Offline ou Play Player
```

## Solução

- `MasterPulse.Domain`: entidades e contratos de negócio.
- `MasterPulse.Application`: classificação, hash e casos de uso.
- `MasterPulse.Infrastructure`: Excel, EF Core, SQLite e migrations.
- `MasterPulse.Tests`: testes unitários, persistência e integração.
- `displays/`: documentação e implementação das duas formas de exibição.

Projetos futuros: `MasterPulse.Api` para API, sincronização, SignalR e diagnóstico; `MasterPulse.Web` para a experiência visual conectada.

## Estado atual

Concluído:

1. normalização e classificação conservadora;
2. importação do Excel;
3. hash SHA-256 e deduplicação;
4. Entity Framework Core, SQLite e migration;
5. validação ponta a ponta do Excel até o banco;
6. indicadores e `DashboardSnapshot`, incluindo evolução mensal e comentários publicados recentes.

Concluídos: identidade visual e Gerador do Master Health Play Offline. A sequência pública atual contém indicadores gerais e carrossel contínuo, com quatro cartões visíveis e avanço de um depoimento por vez; a evolução mensal permanece somente nos cálculos internos.

Próxima etapa: aprovar o movimento do carrossel e então implementar o Atualizador USB; o MP4 será validado nos modelos reais de televisão.

Consulte o [roadmap completo](docs/ROADMAP.md), a [arquitetura](docs/ARCHITECTURE.md), as [decisões](docs/decisions/) e a [política de documentação](docs/DOCUMENTATION.md).

## Privacidade

- CPF e outros documentos são usados somente de forma transitória e não possuem coluna no SQLite;
- o nome consentido da paciente é persistido como `PatientDisplayName` somente para depoimentos publicados;
- o nome do profissional pode aparecer no mesmo cartão;
- comentários bloqueados têm seu texto e o nome de exibição da paciente descartados;
- logs e diagnósticos não devem conter conteúdo completo ou dados pessoais;
- planilhas, bancos e credenciais não podem entrar no GitHub.

## Tecnologias

C#, .NET 10, Entity Framework Core, SQLite, ClosedXML, SkiaSharp e xUnit. As etapas conectadas utilizarão ASP.NET Core, SignalR, HTML, CSS e JavaScript.

## Executar os testes

```sh
dotnet test MasterPulse.slnx
```

Documentação é parte da definição de pronto e deve ser atualizada no mesmo commit de qualquer mudança relevante.
