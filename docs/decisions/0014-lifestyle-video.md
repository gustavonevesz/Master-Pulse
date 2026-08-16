# 0014 — Vídeos lifestyle no motor de conteúdo

## Estado

Aceita em 16 de agosto de 2026.

## Contexto

A primeira V1 conectada validou catálogo, sequência, textos, procedimentos, médicos, depoimentos e educação. A experiência, porém, ainda dependia somente de telas estáticas e poderia parecer uma apresentação tradicional. A recepção precisa de movimento e pausas visuais sem recorrer a cirurgia, pressão estética ou mídia sem licença.

## Decisão

- adicionar `LifestyleVideo` ao mesmo catálogo de conteúdo, preservando aprovação, ativo/inativo, agenda, sequência, prioridade e duração;
- armazenar opções específicas em `PlayVideoSettings`, sem criar fonte, playlist ou API paralela;
- aceitar as variantes `Fullscreen`, `Editorial` e `Visual` em um único renderer;
- aceitar preenchimento `Cover` ou `Contain`, poster opcional e loop configurável;
- exigir vídeo mudo nesta V1 para garantir autoplay sem interação e manter a recepção sem áudio inesperado;
- não exibir controles do navegador, picture-in-picture ou reprodução remota;
- usar `preload=metadata`, reproduzir somente o vídeo da tela ativa e pausar/reiniciar os demais;
- manter os elementos e URLs estáveis durante o ciclo da playlist para aproveitar o cache do navegador e evitar downloads repetidos;
- intercalar os tipos pela sequência configurada; um algoritmo automático de balanceamento fica adiado até existir necessidade real de administração em escala;
- usar três WebM abstratos, fictícios e gerados localmente como demonstração, sem baixar imagens ou vídeos externos.

## Segurança e autorização

Um arquivo existente no servidor não é automaticamente público. O vídeo continua sujeito a `IsApprovedForPublicDisplay`, período e estado ativo. URLs absolutas exigem HTTPS; caminhos locais não podem escapar da pasta pública. Vídeos reais de pacientes, médicos, funcionários, resultados ou redes sociais dependerão de origem licenciada e autorização explícita.

## Consequências

- o Player passa a alternar movimento e conteúdo editorial sem perder os componentes existentes;
- a mídia demonstrativa funciona a partir do próprio pacote publicado e não depende de streaming externo;
- o cache offline futuro poderá tratar os arquivos de vídeo como outras mídias versionadas;
- vídeos com áudio são rejeitados pelo catálogo nesta fase;
- administração, transcodificação, CDN e distribuição de mídia permanecem fora da V1.
