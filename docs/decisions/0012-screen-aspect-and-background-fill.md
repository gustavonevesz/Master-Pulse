# 0012 — Proporção de tela e preenchimento externo

## Estado

Aceita em 2 de agosto de 2026.

## Contexto

O conteúdo é produzido em Full HD 16:9. Janelas de navegador mais largas ou mais altas podem deixar áreas externas ao quadro. Usar preto nessas áreas cria a impressão de cantos ou faixas defeituosas. Esticar a imagem deformaria o layout e ampliar até cobrir poderia cortar textos.

## Decisão

- preservar o conteúdo principal em 16:9, sem distorção;
- centralizar o quadro completo na área disponível;
- preencher o espaço externo da prévia com a mesma cor de fundo do painel;
- manter textos e cartões dentro da área segura Full HD;
- validar proporção, modo de imagem e overscan em cada modelo real de televisão;
- não prometer controle sobre barras adicionadas pelo reprodutor interno da própria TV.

## Consequências

- a prévia não apresenta cantos pretos quando a janela não é 16:9;
- o conteúdo permanece inteiro e proporcional;
- televisões configuradas em 16:9, ajuste à tela ou modo equivalente devem preencher corretamente o painel;
- qualquer borda criada pelo hardware será tratada no perfil documentado daquele modelo.
