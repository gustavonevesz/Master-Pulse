# Arquitetura

## Visão geral

```text
Excel local ou Google Sheets
            ↓
Validação e normalização
            ↓
Classificação automática
            ↓
SHA-256 e deduplicação
            ↓
SQLite
            ↓
Indicadores e conteúdo autorizado
            ↓
Play Offline ou Play Player
```

## Componentes

- `MasterPulse.Domain`: entidades e contratos de negócio.
- `MasterPulse.Application`: casos de uso, classificação, hash e importação.
- `MasterPulse.Infrastructure`: fontes externas, Excel, EF Core e SQLite.
- `MasterPulse.Tests`: testes unitários, persistência e integração.
- `MasterHealth.Play.Offline.Generator`: renderer SkiaSharp que transforma o `DashboardSnapshot` em JPEGs Full HD, fallback e manifesto SHA-256.
- `MasterHealth.Play.Offline.Updater`: aplicativo Windows para reconhecer, atualizar e verificar o pendrive.
- `MasterHealth.Play.Player`: player conectado por HDMI.

## Limites de privacidade

Nome e CPF entram no objeto bruto para classificação. CPF permanece transitório e não existe na entidade persistível. Para comentários publicados, o nome consentido é normalizado e persistido em `PatientDisplayName`; comentários bloqueados descartam texto e nome de exibição. Somente conteúdo publicado pode chegar às camadas de exibição.

## Fontes intercambiáveis

`ISurveyResponseSource` permite utilizar Excel no desenvolvimento e Google Sheets na produção sem alterar as regras de negócio.

## Formas de exibição

O Offline gera mídia estática. Um aplicativo Windows detecta apenas pendrives previamente preparados, grava o pacote em área temporária, verifica seus hashes e só então ativa a nova versão. A televisão recebe somente arquivos de mídia; a reprodução automática depende do modelo e da configuração.

O Player consome dados e playlists pela rede, mantém cache e atualiza as telas automaticamente. Ligado por HDMI, o equipamento externo executa o sistema e a televisão atua como monitor.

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
OfflinePackageGenerator
        ↓
FullHdSlideRenderer + logo oficial
        ↓
overview + páginas de depoimentos em 1920 × 1080 + fallback.jpg
        ↓
manifest.json com versão, duração, tamanho e SHA-256
```

A sequência Offline não exibe a evolução mensal; esse cálculo permanece no snapshot para análise interna e produtos futuros. A prévia preserva o quadro 16:9 e preenche áreas excedentes do navegador com a cor de fundo do painel, sem distorção ou corte. O renderer usa SkiaSharp e não depende de navegador ou rede. O manifesto não recebe o conteúdo dos comentários nem identificadores de respostas. A primeira saída usa JPEG porque o codec de vídeo ainda depende dos testes nas televisões reais.

O DTO visual dos comentários inclui texto, data, nome consentido da paciente, nome do profissional e as duas notas, mas nunca CPF ou outro número de documento. O renderer divide cada cartão em notas, comentário centralizado verticalmente e identificação separada, adaptando a fonte ao espaço disponível. O snapshot fornece por padrão os 12 depoimentos publicados mais recentes. A prévia animada mantém uma janela de quatro cartões e desloca o trilho uma posição por vez, sem repetição antes do reinício. O gerador ainda cria páginas JPEG de quatro cartões como contingência estática; o movimento no pendrive será codificado em MP4 após a validação de codec nas TVs reais.
