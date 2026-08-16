# Arquitetura

## Visão geral

```text
Fontes de pesquisa        Fontes editoriais autorizadas
Excel / Google Sheets     JSON / API / banco / importação
          ↓                              ↓
Validação, classificação e normalização de cada fonte
                         ↓
      Modelo interno e catálogo de conteúdo público
                         ↓
          Playlist do Master Health Play Player
                         ↓
        computador ou mini-PC → HDMI → televisão

O DashboardSnapshot e o Gerador Offline permanecem disponíveis como
contingência, usando a mesma base segura de avaliações.
```

## Componentes

- `MasterPulse.Domain`: entidades e contratos de negócio.
- `MasterPulse.Application`: casos de uso, classificação, hash e importação.
- `MasterPulse.Infrastructure`: fontes externas, Excel, EF Core e SQLite.
- `MasterPulse.Tests`: testes unitários, persistência e integração.
- `MasterPulse.Application/Play`: contrato intercambiável de fontes, catálogo normalizado, agenda, aprovação pública e adaptador de depoimentos publicados.
- `MasterHealth.Play.Offline.Generator`: renderer SkiaSharp que transforma o `DashboardSnapshot` em JPEGs Full HD, fallback e manifesto SHA-256.
- `MasterHealth.Play.Offline.Updater`: aplicativo Windows planejado para reconhecer, atualizar e verificar o pendrive.
- `MasterHealth.Play.Player`: aplicação ASP.NET Core conectada, com endpoint de playlist e experiência Full HD em HTML, CSS e JavaScript.

## Limites de privacidade

Nome e CPF entram no objeto bruto para classificação. CPF permanece transitório e não existe na entidade persistível. Para comentários publicados, o nome consentido é normalizado e persistido em `PatientDisplayName`; comentários bloqueados descartam texto e nome de exibição. Somente conteúdo publicado pode chegar às camadas de exibição.

## Fontes intercambiáveis

`ISurveyResponseSource` permite utilizar Excel no desenvolvimento e Google Sheets na produção sem alterar as regras de negócio. `IPlayContentSource` cumpre o mesmo papel para conteúdo editorial: a V1 usa JSON fictício e fontes futuras poderão usar API, banco, pasta autorizada, importação ou administração.

`PlayContentCatalogService` é o limite entre fonte e tela. Ele descarta conteúdo inativo, não aprovado ou fora do período; normaliza textos; rejeita identificadores duplicados, tipos inválidos e URLs de imagem inseguras; e entrega itens ordenados por sequência e prioridade. A playlist nunca consome diretamente um sistema corporativo.

Os tipos internos atuais são `Dream`, `LifestyleVideo`, `Procedure`, `Doctor`, `Testimonial`, `Educational`, `Journey`, `Institutional` e `Result`. O modelo aceita título, texto curto, imagem, pessoa, especialidade, médico, paciente consentida, notas, etapas, chamada, duração e programação. Campos específicos só são usados pelos tipos que precisam deles.

`LifestyleVideo` reutiliza todos os campos comuns e adiciona `PlayVideoSettings`: arquivo ou URL, poster opcional, variante visual, modo de preenchimento, mute e loop. A V1 exige mute para autoplay confiável e aceita somente caminho local seguro ou HTTPS. Os três WebM demonstrativos são abstratos e pertencem ao pacote; nenhuma mídia externa é baixada.

## Formas de exibição

O Offline gera mídia estática e permanece como contingência. Um futuro aplicativo Windows detectará apenas pendrives previamente preparados, gravará o pacote em área temporária, verificará seus hashes e só então ativará a nova versão. A televisão recebe somente arquivos de mídia; a reprodução automática depende do modelo e da configuração.

O Player é a entrega principal. Na fatia atual, ele lê um catálogo JSON fictício pelo servidor, publica uma API de playlist e alterna widgets editoriais e vídeos em tela cheia. Na evolução conectada, consumirá dados e playlists centralizados, manterá cache da última versão válida e atualizará as telas automaticamente. Ligado por HDMI, o equipamento externo executa o sistema e a televisão atua como monitor.

```text
IPlayContentSource[]
        ↓
PlayContentCatalogService
        ↓
GET /api/player/playlist
        ↓
renderizadores por tipo + temporizado
        ↓
quadro Full HD responsivo ao espaço disponível
```

O renderer de vídeo possui variantes Fullscreen, Editorial e Visual. Todos usam `<video>` sem controles, `playsinline` e carregamento inicial de metadados. Na troca de tela, o Player pausa e reinicia vídeos inativos; somente o item atual recebe `play()`. Quando a aba fica oculta, o temporizador e todos os vídeos são pausados. Isso mantém consumo previsível e evita múltiplas reproduções simultâneas.

## Limite entre computador, pendrive e TV

```text
Gerador Offline → pacote versionado → Atualizador USB → pendrive preparado
                                                        ↓
                                           TV reproduz MP4/JPG
```

Não haverá execução automática de programa pelo pendrive. O Atualizador USB fica instalado e em execução no computador, usando os eventos do Windows para perceber a inserção. A TV não executa C# nem o atualizador.

## Indicadores e snapshot

`DashboardSnapshotService` lê as respostas persistidas e delega os cálculos ao `DashboardSnapshotCalculator`, que não depende de banco ou interface visual. O snapshot contém total de respostas, médias de enfermagem e atendimento médico, percentual de notas altas, quantidade no mês, seis meses de evolução, comentários recentes publicados, profissional responsável e horário da geração.

As médias usam todas as respostas válidas, inclusive notas baixas e respostas sem comentário. Uma avaliação conta como nota alta somente quando as duas notas estão entre o mínimo configurado — inicialmente 8 — e 10. A evolução usa a média das duas notas de cada resposta e apresenta meses sem respostas como ausência de valor, não como nota zero.

## Geração Offline

```text
DashboardSnapshot JSON
        ↓
OfflinePackageGenerato
        ↓
FullHdSlideRenderer + logo oficial
        ↓
overview + páginas de depoimentos em 1920 × 1080 + fallback.jpg
        ↓
manifest.json com versão, duração, tamanho e SHA-256
```

A sequência Offline não exibe a evolução mensal; esse cálculo permanece no snapshot para análise interna e produtos futuros. A prévia preserva o quadro 16:9 e preenche áreas excedentes do navegador com a cor de fundo do painel, sem distorção ou corte. O renderer usa SkiaSharp e não depende de navegador ou rede. O manifesto não recebe o conteúdo dos comentários nem identificadores de respostas. A primeira saída usa JPEG porque o codec de vídeo ainda depende dos testes nas televisões reais.

O DTO visual dos comentários inclui texto, data, nome consentido da paciente, nome do profissional e as duas notas, mas nunca CPF ou outro número de documento. O renderer divide cada cartão em notas, comentário centralizado verticalmente e identificação separada, adaptando a fonte ao espaço disponível. O snapshot fornece por padrão os 12 depoimentos publicados mais recentes. A prévia animada mantém uma janela de quatro cartões e desloca o trilho uma posição por vez, sem repetição antes do reinício. O gerador ainda cria páginas JPEG de quatro cartões como contingência estática; o movimento no pendrive será codificado em MP4 após a validação de codec nas TVs reais.

## Conteúdo público e integrações corporativas

Todo item do Player exige aprovação explícita para exibição pública. O adaptador de depoimentos recebe somente `PublishedCommentDto`, preservando o limite já existente: comentários bloqueados nunca chegam à interface. Dados fictícios de demonstração permanecem claramente identificados no repositório.

Fotos de médicos e resultados não serão coletados por raspagem. Uma integração futura deverá usar API, banco, pasta autorizada, importação controlada ou cadastro administrativo, entregando somente campos destinados à recepção. E-mails, documentos, dados clínicos, informações internas e credenciais permanecem fora do catálogo e do dispositivo.

O mesmo princípio vale para vídeo: arquivo disponível internamente não significa mídia autorizada para televisão. Produções da clínica, bancos licenciados, depoimentos e resultados só poderão entrar por uma fonte que registre aprovação pública explícita.
