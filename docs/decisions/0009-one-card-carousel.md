# 0009 — Carrossel contínuo de um cartão por vez

## Estado

Aceita em 2 de agosto de 2026. Atualiza a rotação definida na decisão 0006.

## Contexto

Trocar páginas inteiras com quatro depoimentos não produz o movimento desejado. A tela deve manter quatro cartões visíveis enquanto apenas uma posição avança por transição: o primeiro cartão sai pela esquerda, os três seguintes avançam e um novo cartão entra pela direita.

## Decisão

- manter quatro cartões visíveis em telas Full HD;
- avançar exatamente um depoimento por vez;
- usar transição horizontal suave de aproximadamente 1,1 segundo;
- iniciar um novo avanço a cada 6,5 segundos, fazendo cada cartão permanecer visível por aproximadamente 26 segundos;
- percorrer todos os depoimentos antes de reiniciar o ciclo;
- usar a prévia no navegador para validar o movimento;
- produzir o movimento no pendrive por MP4 depois de validar o codec nas televisões reais;
- manter JPEGs como contingência estática, sem prometer animação onde a TV não oferece esse recurso.

## Consequências

- o público percebe uma fila contínua de depoimentos, sem troca brusca do grupo inteiro;
- um novo comentário entra por vez e os três anteriores permanecem como referência visual;
- a duração total da tela de depoimentos cresce conforme a quantidade de comentários;
- a compatibilidade do MP4 passa a fazer parte obrigatória do teste de cada modelo de televisão.
