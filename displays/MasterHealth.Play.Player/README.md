# Master Health Play Playe

Plataforma conectada de conteúdo para a recepção da Master Health. Um computador ou mini-PC executa o Player pela rede e envia a imagem por HDMI; a televisão funciona como monitor.

O público é formado por pacientes, acompanhantes e visitantes. A tela deve conduzir uma experiência de desejo responsável, informação, confiança e decisão consciente, sem pressão psicológica nem promessa de resultado.

## Visão do produto

```text
Pesquisas        Conteúdo editorial        Médicos e mídia autorizada
    ↓                    ↓                            ↓
        normalização e modelo interno público
                         ↓
              catálogo e playlist
                         ↓
             Master Health Play Playe
                         ↓ HDMI
                    televisão
```

O pendrive deixou de ser o mecanismo principal de atualização. O [Master Health Play Offline](../MasterHealth.Play.Offline/README.md) permanece preservado como contingência.

## O que existe nesta V1

- aplicação ASP.NET Core com endpoint de saúde e playlist;
- catálogo independente da fonte por `IPlayContentSource`;
- aprovação pública, ativo/inativo, agenda, ordem, prioridade e duração;
- validação conservadora de identificadores, campos obrigatórios e URLs de imagem;
- sequência Full HD automática em HTML, CSS e JavaScript;
- visual editorial com tipografia grande, respiro e movimento discreto;
- renderização inicial de sonho, procedimento, médico, depoimento, educação, jornada e institucional;
- tipo `Result` previsto no modelo, sem antes/depois real nesta etapa;
- adaptador de `PublishedCommentDto` para reaproveitar avaliações já autorizadas;
- conteúdo fictício configurável fora do código da interface.

O catálogo de demonstração fica em `src/MasterHealth.Play.Player/Content/reception-content.json`. Ele serve para validar a narrativa e não representa banco de produção ou painel administrativo.

## Tipos de conteúdo

| Tipo | Uso |
|---|---|
| `Dream` | mensagem aspiracional responsável |
| `Procedure` | apresentação curta de procedimento |
| `Doctor` | foto, nome, especialidade e apresentação |
| `Testimonial` | depoimento, paciente consentida, médico e notas |
| `Educational` | orientação ou dúvida frequente |
| `Journey` | etapas da experiência do paciente |
| `Institutional` | estrutura e filosofia com o paciente no centro |
| `Result` | resultado autorizado, preparado para versão futura |

Cada item pode definir título, apoio, texto, imagem, pessoa, especialidade, chamada, duração, sequência, prioridade e período. Campos específicos são opcionais, mas médico, depoimento e jornada possuem validações próprias.

## Segurança de publicação

Um item só chega à playlist quando possui simultaneamente:

- `isActive: true`;
- `isApprovedForPublicDisplay: true`;
- identificador e tipo válidos;
- data dentro do período configurado, quando houver;
- conteúdo mínimo exigido pelo tipo.

URLs absolutas de imagens aceitam somente HTTPS. Caminhos locais não podem navegar para diretórios superiores. Isso não substitui autorização de imagem: a fonte continua responsável por fornecer somente mídia aprovada.

Depoimentos vindos da pesquisa passam pelo classificador existente antes de serem adaptados. O Player nunca recebe CPF, documento, comentários bloqueados ou texto integral de fontes internas.

## Executa

```sh
dotnet run --project displays/MasterHealth.Play.Player/src/MasterHealth.Play.Playe
```

Depois, abrir o endereço informado pelo terminal. Para testar em tela cheia, pressione `F`; as setas avançam ou retornam telas durante a revisão.

Endpoints iniciais:

- `GET /health`: estado básico do processo;
- `GET /api/player/playlist`: catálogo normalizado para a recepção.

## Alterar o conteúdo de demonstração

Editar apenas `Content/reception-content.json`, usando dados fictícios. Uma mudança de texto, ordem ou duração não exige alterar HTML ou JavaScript. Conteúdo real, fotos reais, planilhas e credenciais não entram no repositório.

O tempo permitido por item é de 8 a 60 segundos. A sequência é ordenada por `sequence` e, em empate, por `priority`. Itens inválidos são excluídos e relatados em `issues` no endpoint da playlist.

## Reaproveitamento do sistema atual

- `DashboardSnapshot` continua calculando indicadores e depoimentos publicados;
- `PublishedTestimonialContentMapper` transforma somente esses depoimentos seguros em itens do Player;
- o renderer e o carrossel Offline não foram reescritos;
- logo, cores, proporção 16:9 e princípios de legibilidade foram preservados;
- Excel e o futuro Google Sheets permanecem atrás de `ISurveyResponseSource`.

## Próximas fatias

1. conectar o catálogo ao `DashboardSnapshotService` e substituir o depoimento fictício pelos publicados;
2. persistir conteúdo editorial no servidor e criar administração simples;
3. implementar Google Sheets e sincronização recorrente;
4. adicionar versão de playlist, cache local e recuperação sem rede;
5. integrar fotos de médicos por fonte corporativa oficialmente autorizada;
6. implantar no Oracle e configurar o mini-PC em modo quiosque;
7. adicionar SignalR, diagnóstico e monitoramento depois da sincronização básica estar estável.

## Integração futura de médicos

O contrato permite trocar a origem do conteúdo sem alterar a interface. A fonte futura poderá ser API, banco, pasta autorizada, importação ou cadastro administrativo.

Não será feita raspagem de `arquivosmaster.clickpontonet.com.br`. Primeiro será necessário confirmar, dentro da empresa, a forma oficial de acesso e quais campos/fotos são autorizados para exibição pública. Caso o sistema só seja acessível na rede interna, um conector local poderá enviar ao servidor somente o subconjunto público.

## Funcionamento offline planejado

1. o Player consulta a versão da playlist;
2. baixa catálogo e mídias aprovados;
3. valida e ativa a nova versão;
4. mantém localmente a última versão válida;
5. continua exibindo essa versão se a rede cair;
6. sincroniza novamente quando a conexão voltar.

Esse cache ainda não faz parte da fatia atual. Até sua implementação, a V1 precisa do servidor disponível para carregar a playlist.

## Critério de conclusão do produto conectado

O equipamento deverá ligar, abrir o Player sozinho, receber conteúdo novo sem intervenção, manter a última playlist durante falhas, recuperar-se automaticamente e nunca expor dados que não tenham sido destinados explicitamente à recepção.
