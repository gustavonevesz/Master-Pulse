# Roadmap

## Concluído

1. Regras de comentários: normalização e classificação conservadora.
2. Importação: Excel, SHA-256 e deduplicação.
3. Persistência: Entity Framework Core, SQLite e migration inicial.
4. Validação ponta a ponta: Excel até SQLite e reimportação idempotente.
5. Indicadores e `DashboardSnapshot`: médias, percentual de notas altas, volume mensal, evolução e comentários recentes.
6. Identidade visual e Gerador do Master Health Play Offline: marca pública Master Health, JPEG Full HD, quatro cartões verticais, paciente consentida, profissional responsável, notas destacadas, comentários centralizados, sequência sem a tela de evolução e carrossel contínuo de um cartão por vez.
7. Fundação do Master Health Play Player: catálogo extensível, oito tipos, fonte intercambiável, aprovação pública, agenda, ordem, prioridade, adaptador de depoimentos, API de playlist, endpoint de saúde e primeira experiência editorial Full HD com dados fictícios.

## Próximas etapas do Playe

8. Conectar avaliações reais autorizadas: compor o catálogo com `DashboardSnapshotService`, mantendo a classificação existente e sem levar conteúdo bloqueado ao Player.
9. Google Sheets e sincronização recorrente: implementar a fonte de produção sem acoplar regras de negócio à planilha.
10. Persistência e administração editorial: cadastrar textos aspiracionais, procedimentos, médicos, educação, campanhas, ordem, prioridade, período e ativo/inativo sem editar código.
11. Sincronização resiliente: versionar playlist e mídias, baixar, validar, manter cache da última versão válida e recuperar após queda de rede.
12. Fotos de médicos: confirmar uma fonte corporativa oficial e autorizada; integrar por API, banco, pasta, importação ou conector local, nunca por raspagem improvisada.
13. Implantação Oracle: HTTPS, configuração, backup, logs sem dados pessoais, monitoramento e documentação operacional.
14. Piloto HDMI: instalar em computador ou mini-PC, configurar modo quiosque e inicialização automática, validar proporção, legibilidade, estabilidade e comportamento da TV.
15. Atualização em tempo real e diagnóstico: SignalR, consulta periódica de segurança e estado de cada Player.

## Contingência Offline

16. Inventariar as televisões reais: USB, sistema de arquivos, codec MP4, proporção 16:9, overscan, repetição, início automático e HDMI-CEC.
17. Implementar o Atualizador USB: preparação, reconhecimento, gravação temporária, SHA-256 e recuperação de falhas.
18. Validar o MP4 do carrossel nos aparelhos compatíveis, mantendo JPEG como fallback.

O Offline permanece preservado, mas o Player conectado é a prioridade porque permite atualização automática e uma experiência de conteúdo mais ampla.

Cada etapa é executada, testada, documentada e commitada antes do início da seguinte.
