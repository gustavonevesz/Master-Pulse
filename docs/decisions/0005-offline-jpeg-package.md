# 0005 — Pacote Offline inicial em JPEG Full HD

## Estado

Aceita em 1 de agosto de 2026. A tela de evolução foi posteriormente removida pela decisão 0010.

## Contexto

O formato de vídeo e o comportamento de repetição variam entre televisões. Ainda não existe um inventário dos modelos instalados, portanto escolher antecipadamente um codec de MP4 poderia produzir um arquivo incompatível.

Ao mesmo tempo, é necessário construir e validar o padrão visual, gerar mídia pronta para pendrive e fornecer hashes para a futura atualização segura.

## Decisão

O primeiro Gerador Offline produzirá telas JPEG em 1920 × 1080, uma imagem de contingência e um `manifest.json`. Indicadores terão duração sugerida de 10 segundos, evolução 12 segundos e cada página de depoimentos 30 segundos.

O pacote conterá:

- visão geral dos indicadores;
- evolução mensal da satisfação;
- páginas com até quatro comentários positivos recentes e suas duas notas;
- imagem de contingência;
- versão, dimensões, tamanho, finalidade e SHA-256 de cada mídia.

O layout será desenhado em C# com SkiaSharp, usando a logo oficial clara, fundo escuro, alto contraste e margens próprias para televisão. O manifesto terá apenas metadados técnicos e nunca incluirá comentários ou identificadores de respostas.

O MP4 será acrescentado somente depois de testar codec, resolução, início e repetição nas TVs reais. Se uma TV não reproduzir apresentação de imagens de maneira adequada, o mesmo renderer fornecerá os quadros para a codificação de vídeo compatível.

## Consequências

- a identidade visual e a integridade do pacote podem ser testadas antes do inventário das TVs;
- os JPEGs possuem ampla compatibilidade, mas a reprodução automática em sequência ainda depende do aparelho;
- o pacote é reproduzível a partir de um `DashboardSnapshot` JSON;
- a geração não depende de navegador, internet ou serviço externo;
- a etapa visual precisa de aprovação humana do layout demonstrativo antes de ser considerada encerrada.
