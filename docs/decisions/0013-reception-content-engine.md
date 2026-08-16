# 0013 — Player conectado como motor de conteúdo da recepção

## Estado

Aceita em 16 de agosto de 2026. Atualiza a prioridade definida na decisão 0001.

## Contexto

O carrossel de avaliações validou identidade visual, legibilidade à distância e movimento. Entretanto, o pendrive não mantém o conteúdo sincronizado e uma sequência formada apenas por indicadores e avaliações não representa a experiência desejada para pacientes e visitantes na recepção.

O produto precisa combinar mensagens aspiracionais responsáveis, procedimentos, médicos, depoimentos, educação, jornadas, resultados autorizados e conteúdo institucional. Fontes futuras incluem Google Sheets, API, banco, pasta autorizada, importação e cadastro administrativo.

## Decisão

- o `Master Health Play Player`, executado em computador ou mini-PC conectado à TV por HDMI, passa a ser a entrega principal;
- o Offline por pendrive permanece preservado como contingência e não será o mecanismo normal de atualização;
- inserir entre as fontes e a interface um catálogo interno com tipos de conteúdo, normalização, aprovação explícita, período, estado, ordem, prioridade e duração;
- manter `DashboardSnapshot` e o carrossel Offline existentes; depoimentos publicados poderão ser adaptados para o catálogo sem reclassificação;
- nenhum item entra na playlist sem `IsActive` e `IsApprovedForPublicDisplay` explícitos;
- fontes corporativas fornecerão apenas dados previamente separados e autorizados para exibição pública;
- não integrar nem extrair dados diretamente do portal corporativo antes de existir uma forma oficial de acesso;
- iniciar com JSON fictício administrável para validar o motor e a experiência, substituindo-o gradualmente por API e administração sem reconstruir a interface.

## V1

- catálogo e validação dos oito tipos planejados;
- sequência automática Full HD com conteúdo fictício configurável;
- adaptador dos depoimentos já publicados;
- endpoint de playlist e saúde;
- composição visual para sonho, procedimento, médico, depoimento, educação, jornada e institucional.

## Futuro preparado

- Google Sheets e banco central;
- administração de conteúdo, campanhas e agenda;
- fotos autorizadas de médicos por API, pasta ou importação;
- mídia de resultados com consentimento específico;
- sincronização, cache offline, SignalR e diagnóstico remoto;
- implantação Oracle e modo quiosque no equipamento HDMI.

## Consequências

- o trabalho visual e as regras de pesquisa existentes continuam válidos;
- novos tipos de conteúdo não exigem um sistema separado;
- o JSON atual é uma fonte transitória, não o banco definitivo;
- fotos, avaliações e resultados exigem autorização na origem;
- a implantação pode evoluir em fatias pequenas, reduzindo risco técnico e de privacidade.
