# 0010 — Remoção da tela de evolução no Offline

## Estado

Aceita em 2 de agosto de 2026. Atualiza as decisões 0005 e 0006.

## Contexto

A tela pública de evolução mensal da satisfação foi considerada desnecessária para a sequência exibida aos pacientes. O carrossel de depoimentos deve continuar e receber a maior parte do tempo de exibição.

## Decisão

- remover a tela **Evolução da satisfação** do Master Health Play Offline;
- manter a tela de indicadores gerais;
- manter o carrossel contínuo de depoimentos;
- definir a sequência pública como indicadores gerais e carrossel;
- manter o cálculo de evolução no `DashboardSnapshot`, pois ele continua útil para análises internas e para produtos conectados futuros;
- remover `slide-02-trend.jpg` do pacote e apagar esse arquivo legado quando o gerador reutilizar uma pasta antiga.

## Consequências

- a televisão passa mais tempo nos depoimentos;
- o pacote Offline fica menor e possui uma etapa pública a menos;
- os dados históricos continuam disponíveis no núcleo do sistema sem aparecer na televisão;
- pacotes antigos são limpos durante uma nova geração para não reproduzir a página removida por engano.
