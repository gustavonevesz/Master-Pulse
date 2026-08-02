# 0004 — Cálculo dos indicadores do painel

## Estado

Aceita em 1 de agosto de 2026.

## Contexto

Os filtros conservadores decidem quais comentários podem aparecer, mas não podem excluir avaliações negativas das estatísticas. Também é necessário entregar o mesmo conjunto de dados ao Play Offline e ao futuro Player.

## Decisão

O `DashboardSnapshot` será produzido na camada de aplicação por um calculador independente de banco e interface. Ele conterá:

- total de respostas válidas;
- médias de enfermagem e atendimento médico;
- percentual de avaliações em que as duas notas estão entre 8 e 10;
- quantidade de respostas no mês atual;
- evolução dos últimos seis meses;
- comentários publicados mais recentes;
- data e hora da geração.

As médias e a evolução usarão todas as respostas válidas. O resultado da classificação do comentário não altera esses cálculos. Meses sem respostas terão média e percentual ausentes, evitando representar ausência de dados como nota zero.

Os valores decimais serão arredondados para duas casas. O mínimo de nota alta, a quantidade de meses e o limite de comentários serão configuráveis.

## Consequências

- Offline e Player poderão consumir o mesmo snapshot;
- os indicadores não serão artificialmente favorecidos pelo filtro de comentários;
- comentários bloqueados não chegarão ao snapshot;
- a leitura completa é adequada ao volume inicial de aproximadamente 4.000 respostas e poderá ser substituída por agregações no banco se o volume crescer significativamente.
