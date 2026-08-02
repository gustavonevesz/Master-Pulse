# Master Health Play Offline

Primeira entrega visual do Master Health Play, destinada a televisões que reproduzem conteúdo diretamente por pendrive.

## Objetivo

Gerar uma apresentação Full HD de qualidade, simples de instalar e adequada a TVs que não possuem navegador, aplicativo ou rede confiável. A televisão reproduz mídia pronta; toda importação e classificação ocorre antes da geração.

## Fluxo

```text
Planilha → Master Pulse → Indicadores → Gerador Offline → Pendrive → TV
```

## Conteúdo previsto

- total de avaliações;
- médias de enfermagem e atendimento médico;
- percentual de notas altas;
- evolução da satisfação;
- comentários positivos aprovados automaticamente;
- identidade visual e data da geração.

## Saída planejada

```text
output/
├── master-health-play.mp4
├── fallback.jpg
└── manifest.json
```

O codec e o perfil final serão definidos após os testes nas televisões reais.

## Atualização

1. Importar a planilha.
2. Gerar um novo pacote.
3. Conferir versão e data.
4. Copiar os arquivos para o pendrive.
5. Substituir o conteúdo na televisão.

## Limitações

- atualização manual;
- sem Google Sheets direto na TV;
- sem SignalR ou diagnóstico remoto;
- comportamento de repetição dependente do modelo da televisão.

## Privacidade

O pacote não conterá planilha, banco, nome ou CPF. Somente comentários classificados como `Published` poderão aparecer. O manifesto terá apenas metadados técnicos.

## Etapas

1. Concluir os indicadores.
2. Criar o padrão visual Full HD.
3. Montar telas e sequência.
4. Gerar vídeo e imagem de contingência.
5. Testar em computador e TVs reais.
6. Documentar a preparação e atualização do pendrive.

## Conclusão esperada

O pacote deverá iniciar corretamente, repetir sem interrupções, permanecer legível à distância e não expor dados pessoais.

## Estado atual

Estrutura documentada. A implementação começará depois dos indicadores.
