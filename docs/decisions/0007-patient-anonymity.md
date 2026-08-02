# 0007 — Anonimização do paciente nas telas

## Estado

Aceita em 2 de agosto de 2026.

## Contexto

A pesquisa contém nome do paciente, comentário, notas e contexto de atendimento em saúde. Foi considerada a possibilidade de exibir o nome do paciente junto ao depoimento, mas isso aumentaria desnecessariamente a exposição de dados pessoais em uma televisão compartilhada.

## Decisão

- o nome e o CPF do paciente continuam transitórios, não persistidos e nunca enviados ao pacote de exibição;
- o cartão usa apenas a identificação **Paciente Master Health**;
- o profissional responsável pode ser exibido como informação institucional do atendimento;
- qualquer mudança futura para identificar pacientes dependerá de autorização formal da empresa, base legal e consentimento adequados, revisão de privacidade e alteração explícita desta decisão;
- planilhas reais e pacotes contendo dados de pacientes não entram no GitHub.

## Consequências

- a tela continua útil sem revelar quem realizou um atendimento de saúde;
- a identidade do profissional ajuda a contextualizar o depoimento;
- o modelo de dados para exibição não oferece acidentalmente nome ou CPF do paciente ao renderer;
- uma eventual mudança exigirá revisão técnica e jurídica, não apenas uma alteração visual.
